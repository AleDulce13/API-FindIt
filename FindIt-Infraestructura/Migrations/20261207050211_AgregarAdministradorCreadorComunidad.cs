using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FindIt_Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAdministradorCreadorComunidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId1",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ComunidadId1",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ComunidadId1",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "AdministradorCreadorId",
                table: "Comunidades",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comunidades_AdministradorCreadorId",
                table: "Comunidades",
                column: "AdministradorCreadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comunidades_AspNetUsers_AdministradorCreadorId",
                table: "Comunidades",
                column: "AdministradorCreadorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comunidades_AspNetUsers_AdministradorCreadorId",
                table: "Comunidades");

            migrationBuilder.DropIndex(
                name: "IX_Comunidades_AdministradorCreadorId",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "AdministradorCreadorId",
                table: "Comunidades");

            migrationBuilder.AddColumn<int>(
                name: "ComunidadId1",
                table: "AspNetUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ComunidadId1",
                table: "AspNetUsers",
                column: "ComunidadId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId1",
                table: "AspNetUsers",
                column: "ComunidadId1",
                principalTable: "Comunidades",
                principalColumn: "Id");
        }
    }
}
