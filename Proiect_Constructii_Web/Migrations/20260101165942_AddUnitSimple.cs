using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Devize_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitSimple : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Material",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Material");
        }
    }
}
