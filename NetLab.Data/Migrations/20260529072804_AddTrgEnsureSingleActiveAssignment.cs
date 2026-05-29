using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTrgEnsureSingleActiveAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER TRIGGER dbo.trg_EnsureSingleActiveAssignment
                ON MasterAssignments
                AFTER INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;

                    IF EXISTS (
                        SELECT 1
                        FROM MasterAssignments ma
                        INNER JOIN inserted i ON ma.OrderId = i.OrderId AND ma.MasterAssignmentTypeId = i.MasterAssignmentTypeId
                        WHERE ma.RelievedAt IS NULL
                        GROUP BY ma.OrderId, ma.MasterAssignmentTypeId
                        HAVING COUNT(*) > 1
                    )
                    BEGIN
                        ROLLBACK TRANSACTION;
                        THROW 50002, 'Concurrency conflict: This order is already assigned to another master for this task type.', 1;
                    END
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_EnsureSingleActiveAssignment;");
        }
    }
}
