using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelesWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class CreacionDeBDD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Usuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Contraseña = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Hoteles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estrellas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hoteles", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Contraseña = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Genero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nacionalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DNI_Pasaporte = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Habitaciones",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Caracteristicas = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MaxHuespedes = table.Column<int>(type: "int", nullable: false),
                    ID_Hotel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitaciones", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Habitaciones_Hoteles_ID_Hotel",
                        column: x => x.ID_Hotel,
                        principalTable: "Hoteles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ImgHoteles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Hotel = table.Column<int>(type: "int", nullable: false),
                    URL = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImgHoteles", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ImgHoteles_Hoteles_ID_Hotel",
                        column: x => x.ID_Hotel,
                        principalTable: "Hoteles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ImgHabitaciones",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Habitacion = table.Column<int>(type: "int", nullable: false),
                    URL = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImgHabitaciones", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ImgHabitaciones_Habitaciones_ID_Habitacion",
                        column: x => x.ID_Habitacion,
                        principalTable: "Habitaciones",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Cliente = table.Column<int>(type: "int", nullable: false),
                    ID_Hotel = table.Column<int>(type: "int", nullable: false),
                    ID_Habitacion = table.Column<int>(type: "int", nullable: false),
                    FechaEntrada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaSalida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CantidadHuespedes = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pendiente")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Reservas_Habitaciones_ID_Habitacion",
                        column: x => x.ID_Habitacion,
                        principalTable: "Habitaciones",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Reservas_Hoteles_ID_Hotel",
                        column: x => x.ID_Hotel,
                        principalTable: "Hoteles",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Reservas_Usuarios_ID_Cliente",
                        column: x => x.ID_Cliente,
                        principalTable: "Usuarios",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Reserva = table.Column<int>(type: "int", nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pagos_Reservas_ID_Reserva",
                        column: x => x.ID_Reserva,
                        principalTable: "Reservas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reseñas",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Estrellas = table.Column<int>(type: "int", nullable: false),
                    ID_Cliente = table.Column<int>(type: "int", nullable: false),
                    ID_Hotel = table.Column<int>(type: "int", nullable: false),
                    ID_Reserva = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reseñas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Reseñas_Hoteles_ID_Hotel",
                        column: x => x.ID_Hotel,
                        principalTable: "Hoteles",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Reseñas_Reservas_ID_Reserva",
                        column: x => x.ID_Reserva,
                        principalTable: "Reservas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reseñas_Usuarios_ID_Cliente",
                        column: x => x.ID_Cliente,
                        principalTable: "Usuarios",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admins_Correo",
                table: "Admins",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_ID_Hotel",
                table: "Habitaciones",
                column: "ID_Hotel");

            migrationBuilder.CreateIndex(
                name: "IX_ImgHabitaciones_ID_Habitacion",
                table: "ImgHabitaciones",
                column: "ID_Habitacion");

            migrationBuilder.CreateIndex(
                name: "IX_ImgHoteles_ID_Hotel",
                table: "ImgHoteles",
                column: "ID_Hotel");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_ID_Reserva",
                table: "Pagos",
                column: "ID_Reserva");

            migrationBuilder.CreateIndex(
                name: "IX_Reseñas_ID_Cliente",
                table: "Reseñas",
                column: "ID_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_Reseñas_ID_Hotel",
                table: "Reseñas",
                column: "ID_Hotel");

            migrationBuilder.CreateIndex(
                name: "IX_Reseñas_ID_Reserva",
                table: "Reseñas",
                column: "ID_Reserva");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ID_Cliente",
                table: "Reservas",
                column: "ID_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ID_Habitacion",
                table: "Reservas",
                column: "ID_Habitacion");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ID_Hotel",
                table: "Reservas",
                column: "ID_Hotel");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "ImgHabitaciones");

            migrationBuilder.DropTable(
                name: "ImgHoteles");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "Reseñas");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "Habitaciones");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Hoteles");
        }
    }
}
