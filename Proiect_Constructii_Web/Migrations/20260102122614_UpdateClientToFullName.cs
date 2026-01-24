using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Devize_Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdateClientToFullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estimate_Client_ClientID",
                table: "Estimate");

            migrationBuilder.AlterColumn<int>(
                name: "ClientID",
                table: "Estimate",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Client",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Estimate_Client_ClientID",
                table: "Estimate",
                column: "ClientID",
                principalTable: "Client",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estimate_Client_ClientID",
                table: "Estimate");

            migrationBuilder.AlterColumn<int>(
                name: "ClientID",
                table: "Estimate",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Client",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddForeignKey(
                name: "FK_Estimate_Client_ClientID",
                table: "Estimate",
                column: "ClientID",
                principalTable: "Client",
                principalColumn: "ID");
        }
    }
}
