using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaParroquial.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "personas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dni = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nombres = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellidos = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    fechanacimiento = table.Column<DateTime>(name: "fecha_nacimiento", type: "timestamp with time zone", nullable: false),
                    telefono = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    fecharegistro = table.Column<DateTime>(name: "fecha_registro", type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_personas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bautismos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    personaid = table.Column<int>(name: "persona_id", type: "integer", nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    padrino = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    madrina = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    libro = table.Column<int>(type: "integer", nullable: true),
                    folio = table.Column<int>(type: "integer", nullable: true),
                    acta = table.Column<int>(type: "integer", nullable: true),
                    lugar = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ministro = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    observaciones = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bautismos", x => x.id);
                    table.ForeignKey(
                        name: "FK_bautismos_personas_persona_id",
                        column: x => x.personaid,
                        principalTable: "personas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "confirmaciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    personaid = table.Column<int>(name: "persona_id", type: "integer", nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ministro = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    esobispo = table.Column<bool>(name: "es_obispo", type: "boolean", nullable: false),
                    nombreobispo = table.Column<string>(name: "nombre_obispo", type: "character varying(150)", maxLength: 150, nullable: false),
                    padrino = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    libro = table.Column<int>(type: "integer", nullable: true),
                    folio = table.Column<int>(type: "integer", nullable: true),
                    acta = table.Column<int>(type: "integer", nullable: true),
                    lugar = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    observaciones = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_confirmaciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_confirmaciones_personas_persona_id",
                        column: x => x.personaid,
                        principalTable: "personas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_bautismos_persona_id",
                table: "bautismos",
                column: "persona_id");

            migrationBuilder.CreateIndex(
                name: "IX_confirmaciones_persona_id",
                table: "confirmaciones",
                column: "persona_id");

            migrationBuilder.CreateIndex(
                name: "IX_personas_dni",
                table: "personas",
                column: "dni",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bautismos");

            migrationBuilder.DropTable(
                name: "confirmaciones");

            migrationBuilder.DropTable(
                name: "personas");
        }
    }
}
