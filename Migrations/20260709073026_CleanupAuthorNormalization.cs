using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Book_Management.Migrations
{
    /// <inheritdoc />
    public partial class CleanupAuthorNormalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE bp SET bp.AuthorID = a.ID FROM BookProduct bp INNER JOIN Author a ON bp.BookAuthor = a.AuthorName;");
            migrationBuilder.DropColumn(
                name: "BookAuthor",
                table: "BookProduct");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BookAuthor",
                table: "BookProduct",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
