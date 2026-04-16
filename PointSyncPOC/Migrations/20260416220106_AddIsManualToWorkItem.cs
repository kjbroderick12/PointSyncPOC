using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PointSyncPOC.Migrations
{
    /// <inheritdoc />
    public partial class AddIsManualToWorkItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsManual",
                table: "WorkItems",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsManual",
                table: "WorkItems");
        }
    }
}
