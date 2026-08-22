using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Codify.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStudenrUnitAccessTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Units",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "StudentUnitAccesses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GrantedById = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentUnitAccesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentUnitAccesses_AspNetUsers_GrantedById",
                        column: x => x.GrantedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUnitAccesses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUnitAccesses_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentUnitAccesses_GrantedById",
                table: "StudentUnitAccesses",
                column: "GrantedById");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUnitAccesses_UnitId",
                table: "StudentUnitAccesses",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUnitAccesses_UserId",
                table: "StudentUnitAccesses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUnitAccesses_UserId_UnitId",
                table: "StudentUnitAccesses",
                columns: new[] { "UserId", "UnitId" },
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentUnitAccesses");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Units");
        }
    }
}
