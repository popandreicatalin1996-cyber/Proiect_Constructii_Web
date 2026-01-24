using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Devize_Web.Migrations
{
    /// <inheritdoc />
    public partial class FixEstimateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EstimateNumber",
                table: "Estimate",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstimateNumber",
                table: "Estimate");
        }
    }
}
