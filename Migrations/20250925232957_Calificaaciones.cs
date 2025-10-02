using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoWeb.Migrations
{
    /// <inheritdoc />
    public partial class Calificaaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calificaciones",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Estudiante = table.Column<int>(type: "int", nullable: false),
                    ID_Asignatura = table.Column<int>(type: "int", nullable: false),
                    Nota = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Periodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calificaciones", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Calificaciones_Asignaturas_ID_Asignatura",
                        column: x => x.ID_Asignatura,
                        principalTable: "Asignaturas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Calificaciones_Estudiantes_ID_Estudiante",
                        column: x => x.ID_Estudiante,
                        principalTable: "Estudiantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_ID_Asignatura",
                table: "Calificaciones",
                column: "ID_Asignatura");

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_ID_Estudiante_ID_Asignatura_Periodo",
                table: "Calificaciones",
                columns: new[] { "ID_Estudiante", "ID_Asignatura", "Periodo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calificaciones");
        }
    }
}
