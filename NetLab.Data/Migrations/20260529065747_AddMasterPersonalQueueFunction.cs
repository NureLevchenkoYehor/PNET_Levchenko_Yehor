using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterPersonalQueueFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER FUNCTION dbo.tf_GetMasterPersonalQueue (@MasterId UNIQUEIDENTIFIER)
                RETURNS TABLE
                AS
                RETURN
                (
                    SELECT 
                        ma.OrderId,
                        ma.MasterAssignmentTypeId AS AssignmentTypeId,
                        mat.Name AS TaskTypeName,
                        CAST(m.Name + ' ' + dm.Name AS NVARCHAR(250)) AS DeviceInfo,
                        d.Serial AS Serial,
                        o.CustomerIssue AS CustomerIssue,
                        CAST(COALESCE(ma.StartedAt, ma.AssignedAt) AS DATETIME2) AS StartedAt
                    FROM MasterAssignments ma
                    INNER JOIN MasterAssignmentTypes mat ON ma.MasterAssignmentTypeId = mat.Id
                    INNER JOIN Orders o ON ma.OrderId = o.Id
                    INNER JOIN Devices d ON o.DeviceId = d.Id
                    INNER JOIN DeviceModels dm ON d.DeviceModelId = dm.Id
                    INNER JOIN Manufacturers m ON dm.ManufacturerId = m.Id
                    WHERE ma.MasterId = @MasterId AND ma.RelievedAt IS NULL
                );
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.tf_GetMasterPersonalQueue;");
        }
    }
}
