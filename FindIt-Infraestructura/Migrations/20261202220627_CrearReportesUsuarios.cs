using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FindIt_Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class CrearReportesUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReportesUsuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ComunidadId = table.Column<int>(type: "integer", nullable: false),
                    ReportanteId = table.Column<string>(type: "text", nullable: false),
                    UsuarioReportadoId = table.Column<string>(type: "text", nullable: false),
                    Motivo = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    FechaReporte = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportesUsuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportesUsuarios_AspNetUsers_ReportanteId",
                        column: x => x.ReportanteId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportesUsuarios_AspNetUsers_UsuarioReportadoId",
                        column: x => x.UsuarioReportadoId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportesUsuarios_Comunidades_ComunidadId",
                        column: x => x.ComunidadId,
                        principalTable: "Comunidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportesUsuarios_ComunidadId",
                table: "ReportesUsuarios",
                column: "ComunidadId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportesUsuarios_ReportanteId",
                table: "ReportesUsuarios",
                column: "ReportanteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportesUsuarios_UsuarioReportadoId",
                table: "ReportesUsuarios",
                column: "UsuarioReportadoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportesUsuarios");
        }
    }
}
