using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSpFinalizeRepairOrderWithCursor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.sp_FinalizeRepairOrder
                    @OrderId UNIQUEIDENTIFIER,
                    @ForceCompleteAll BIT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    DECLARE @UtcNow DATETIME2 = GETUTCDATE();

                    BEGIN TRY
                        BEGIN TRANSACTION;

                        IF @ForceCompleteAll = 1
                        BEGIN
                            UPDATE Issues 
                            SET IssueStatusId = 2, ClosedAt = @UtcNow -- 2 = Completed
                            WHERE OrderId = @OrderId AND (ClosedAt IS NULL OR IssueStatusId = 1);

                            UPDATE o
                            SET CompletedAt = COALESCE(o.CompletedAt, @UtcNow)
                            FROM Operations o
                            INNER JOIN Issues i ON o.IssueId = i.Id
                            WHERE i.OrderId = @OrderId;
                        END
                        ELSE
                        BEGIN
                            DECLARE @IssueId UNIQUEIDENTIFIER;
                            DECLARE @TotalOps INT;
                            DECLARE @CompletedOps INT;

                            DECLARE issue_cursor CURSOR LOCAL FAST_FORWARD FOR 
                                SELECT Id FROM Issues WHERE OrderId = @OrderId AND ClosedAt IS NULL;

                            OPEN issue_cursor;
                            FETCH NEXT FROM issue_cursor INTO @IssueId;

                            WHILE @@FETCH_STATUS = 0
                            BEGIN
                                SELECT 
                                    @TotalOps = COUNT(*), 
                                    @CompletedOps = COUNT(CompletedAt)
                                FROM Operations 
                                WHERE IssueId = @IssueId;

                                IF @TotalOps > 0 AND @CompletedOps = @TotalOps
                                BEGIN
                                    UPDATE Issues SET IssueStatusId = 2, ClosedAt = @UtcNow WHERE Id = @IssueId; -- Completed
                                END
                                ELSE IF @CompletedOps > 0 AND @CompletedOps < @TotalOps
                                BEGIN
                                    UPDATE Issues SET IssueStatusId = 4, ClosedAt = @UtcNow WHERE Id = @IssueId; -- Partially Completed
                                END

                                FETCH NEXT FROM issue_cursor INTO @IssueId;
                            END;

                            CLOSE issue_cursor;
                            DEALLOCATE issue_cursor;
                        END

                        DECLARE @TotalAmount DECIMAL(18,2) = 0;
                        SELECT @TotalAmount = ISNULL(SUM(o.Price), 0)
                        FROM Operations o
                        INNER JOIN Issues i ON o.IssueId = i.Id
                        WHERE i.OrderId = @OrderId AND o.CompletedAt IS NOT NULL;

                        UPDATE Orders
                        SET OrderStatusId = 4,
                            RepairStatusId = 5,
                            TotalAmount = @TotalAmount
                        WHERE Id = @OrderId;

                        UPDATE MasterAssignments
                        SET RelievedAt = @UtcNow
                        WHERE OrderId = @OrderId AND MasterAssignmentTypeId = 2 AND RelievedAt IS NULL;

                        COMMIT TRANSACTION;
                    END TRY
                    BEGIN CATCH
                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_FinalizeRepairOrder;");
        }
    }
}
