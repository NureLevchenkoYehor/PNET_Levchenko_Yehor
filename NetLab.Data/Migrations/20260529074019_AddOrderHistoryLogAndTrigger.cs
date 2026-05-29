using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderHistoryLogAndTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderHistoryLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OldStatusId = table.Column<int>(type: "int", nullable: false),
                    NewStatusId = table.Column<int>(type: "int", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderHistoryLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderHistoryLogs_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderHistoryLogs_OrderId",
                table: "OrderHistoryLogs",
                column: "OrderId");

            migrationBuilder.Sql(@"
                CREATE OR ALTER TRIGGER dbo.trg_Order_OrderStatus_AfterUpdate
                ON Orders
                AFTER UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;

                    IF UPDATE(OrderStatusId)
                    BEGIN
                        INSERT INTO OrderHistoryLogs (Id, OrderId, OldStatusId, NewStatusId, ChangedAt)
                        SELECT 
                            NEWID(),
                            i.Id,
                            d.OrderStatusId,
                            i.OrderStatusId,
                            GETUTCDATE()
                        FROM inserted i
                        INNER JOIN deleted d ON i.Id = d.Id
                        WHERE i.OrderStatusId <> d.OrderStatusId; -- Записуємо лише реальні зміни
                    END
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderHistoryLogs");

            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_Order_OrderStatus_AfterUpdate;");
        }
    }
}
