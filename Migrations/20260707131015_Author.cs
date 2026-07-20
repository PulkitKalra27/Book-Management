using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Book_Management.Migrations
{
    /// <inheritdoc />
    public partial class Author : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookProduct",
                keyColumn: "BookID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BookProduct",
                keyColumn: "BookID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BookProduct",
                keyColumn: "BookID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BookProduct",
                keyColumn: "BookID",
                keyValue: 4);

            migrationBuilder.AddColumn<int>(
                name: "AuthorID",
                table: "BookProduct",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    AuthorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorNo = table.Column<int>(type: "int", nullable: false),
                    AuthorContry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorExist = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.AuthorID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookProduct_AuthorID",
                table: "BookProduct",
                column: "AuthorID");

            migrationBuilder.AddForeignKey(
                name: "FK_BookProduct_Authors_AuthorID",
                table: "BookProduct",
                column: "AuthorID",
                principalTable: "Authors",
                principalColumn: "AuthorID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookProduct_Authors_AuthorID",
                table: "BookProduct");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_BookProduct_AuthorID",
                table: "BookProduct");

            migrationBuilder.DropColumn(
                name: "AuthorID",
                table: "BookProduct");

            migrationBuilder.InsertData(
                table: "BookProduct",
                columns: new[] { "BookID", "BookAuthor", "BookTitle", "CreatedDate", "Genre", "ISBN", "IsAvailable", "IsDeleted", "Price", "PublishedDate", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Shakespeare", "Book", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fiction", 123456, true, false, 3200, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "William", "Copy", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Non-Fiction", 1246558, true, false, 4200, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "james", "car", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Technical", 128758, true, false, 6200, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Thomas", "bikw", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mystery", 12588, true, false, 3200, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }
    }
}
