using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snack_2.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiquidProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    IsCarbonated = table.Column<bool>(type: "bit", nullable: false),
                    Volume = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidProducts_Products_Id",
                        column: x => x.Id,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SaltyProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    IsSpicy = table.Column<bool>(type: "bit", nullable: false),
                    SaltType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaltyProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaltyProducts_Products_Id",
                        column: x => x.Id,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SweetProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    HasChocolate = table.Column<bool>(type: "bit", nullable: false),
                    SugarType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SweetProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SweetProducts_Products_Id",
                        column: x => x.Id,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiquidProducts");

            migrationBuilder.DropTable(
                name: "SaltyProducts");

            migrationBuilder.DropTable(
                name: "SweetProducts");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
