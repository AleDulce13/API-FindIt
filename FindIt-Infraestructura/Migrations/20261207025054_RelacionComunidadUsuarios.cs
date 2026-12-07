using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FindIt_Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class RelacionComunidadUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Comunidades",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Imagen",
                table: "Comunidades",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Logo",
                table: "Comunidades",
                type: "text",
                nullable: true);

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
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers",
                column: "ComunidadId",
                principalTable: "Comunidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId1",
                table: "AspNetUsers",
                column: "ComunidadId1",
                principalTable: "Comunidades",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId1",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ComunidadId1",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "Imagen",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "Logo",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "ComunidadId1",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers",
                column: "ComunidadId",
                principalTable: "Comunidades",
                principalColumn: "Id");
        }
    }
}
