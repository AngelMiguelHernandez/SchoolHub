using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoWeb.Migrations
{
    /// <inheritdoc />
    public partial class relaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstudiantesGrupos_Grupos_GruposId",
                table: "EstudiantesGrupos");

            migrationBuilder.DropIndex(
                name: "IX_EstudiantesGrupos_GruposId",
                table: "EstudiantesGrupos");

            migrationBuilder.DropColumn(
                name: "GruposId",
                table: "EstudiantesGrupos");

            migrationBuilder.CreateIndex(
                name: "IX_EstudiantesGrupos_GrupoId",
                table: "EstudiantesGrupos",
                column: "GrupoId");

            migrationBuilder.AddForeignKey(
                name: "FK_EstudiantesGrupos_Grupos_GrupoId",
                table: "EstudiantesGrupos",
                column: "GrupoId",
                principalTable: "Grupos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstudiantesGrupos_Grupos_GrupoId",
                table: "EstudiantesGrupos");

            migrationBuilder.DropIndex(
                name: "IX_EstudiantesGrupos_GrupoId",
                table: "EstudiantesGrupos");

            migrationBuilder.AddColumn<int>(
                name: "GruposId",
                table: "EstudiantesGrupos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstudiantesGrupos_GruposId",
                table: "EstudiantesGrupos",
                column: "GruposId");

            migrationBuilder.AddForeignKey(
                name: "FK_EstudiantesGrupos_Grupos_GruposId",
                table: "EstudiantesGrupos",
                column: "GruposId",
                principalTable: "Grupos",
                principalColumn: "Id");
        }
    }
}
