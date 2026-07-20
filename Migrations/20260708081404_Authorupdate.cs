using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Book_Management.Migrations
{
    /// <inheritdoc />
    public partial class Authorupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AuthorID",
                table: "BookProduct",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorNo = table.Column<int>(type: "int", nullable: false),
                    AuthorContry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorExist = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookProduct_AuthorID",
                table: "BookProduct",
                column: "AuthorID");

            migrationBuilder.AddForeignKey(
                name: "FK_BookProduct_Author_AuthorID",
                table: "BookProduct",
                column: "AuthorID",
                principalTable: "Author",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookProduct_Author_AuthorID",
                table: "BookProduct");

            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.DropIndex(
                name: "IX_BookProduct_AuthorID",
                table: "BookProduct");

            migrationBuilder.DropColumn(
                name: "AuthorID",
                table: "BookProduct");
        }
    }
}
