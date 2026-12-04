using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FindIt_Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDatosAdministrador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "ComunidadId",
                table: "AspNetUsers",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<bool>(
                name: "AdministradorPendiente",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Institucion",
                table: "AspNetUsers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers",
                column: "ComunidadId",
                principalTable: "Comunidades",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AdministradorPendiente",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Institucion",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "ComunidadId",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Comunidades_ComunidadId",
                table: "AspNetUsers",
                column: "ComunidadId",
                principalTable: "Comunidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
