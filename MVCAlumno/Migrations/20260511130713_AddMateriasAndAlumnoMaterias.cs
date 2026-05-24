using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCAlumno.Migrations
{
    /// <inheritdoc />
    public partial class AddMateriasAndAlumnoMaterias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Materias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Creditos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AlumnoMaterias",
                columns: table => new
                {
                    AlumnoId = table.Column<int>(type: "int", nullable: false),
                    MateriaId = table.Column<int>(type: "int", nullable: false),
                    AlumnoMateriaAlumnoId = table.Column<int>(type: "int", nullable: true),
                    AlumnoMateriaMateriaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlumnoMaterias", x => new { x.AlumnoId, x.MateriaId });
                    table.ForeignKey(
                        name: "FK_AlumnoMaterias_AlumnoMaterias_AlumnoMateriaAlumnoId_AlumnoMateriaMateriaId",
                        columns: x => new { x.AlumnoMateriaAlumnoId, x.AlumnoMateriaMateriaId },
                        principalTable: "AlumnoMaterias",
                        principalColumns: new[] { "AlumnoId", "MateriaId" });
                    table.ForeignKey(
                        name: "FK_AlumnoMaterias_Alumnos_AlumnoId",
                        column: x => x.AlumnoId,
                        principalTable: "Alumnos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlumnoMaterias_Materias_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "Materias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlumnoMaterias_AlumnoMateriaAlumnoId_AlumnoMateriaMateriaId",
                table: "AlumnoMaterias",
                columns: new[] { "AlumnoMateriaAlumnoId", "AlumnoMateriaMateriaId" });

            migrationBuilder.CreateIndex(
                name: "IX_AlumnoMaterias_MateriaId",
                table: "AlumnoMaterias",
                column: "MateriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlumnoMaterias");

            migrationBuilder.DropTable(
                name: "Materias");
        }
    }
}
