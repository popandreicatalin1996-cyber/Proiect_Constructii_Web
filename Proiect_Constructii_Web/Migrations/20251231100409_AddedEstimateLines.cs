using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Devize_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddedEstimateLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstimateLine",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstimateID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstimateLine", x => x.ID);
                    table.ForeignKey(
                        name: "FK_EstimateLine_Estimate_EstimateID",
                        column: x => x.EstimateID,
                        principalTable: "Estimate",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EstimateLine_Material_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "Material",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EstimateLine_EstimateID",
                table: "EstimateLine",
                column: "EstimateID");

            migrationBuilder.CreateIndex(
                name: "IX_EstimateLine_MaterialID",
                table: "EstimateLine",
                column: "MaterialID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstimateLine");
        }
    }
}
