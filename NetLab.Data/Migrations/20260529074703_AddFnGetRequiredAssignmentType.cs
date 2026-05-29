using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFnGetRequiredAssignmentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER FUNCTION dbo.fn_GetRequiredAssignmentType (@OrderStatus INT, @DiagStatus INT, @RepairStatus INT)
                RETURNS INT
                AS
                BEGIN
                    -- 1 = Diagnostic
                    IF (@OrderStatus = 1 AND @DiagStatus = 1) OR (@OrderStatus = 2 AND @DiagStatus = 2)
                        RETURN 1;
                        
                    -- 2 = Repair
                    IF (@OrderStatus = 2 AND @RepairStatus = 1) OR (@OrderStatus = 2 AND @RepairStatus = 2)
                        RETURN 2;
                        
                    RETURN NULL;
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
