using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PIDJunior.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Change_ColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manga_Author_Author_AuthorsId",
                table: "Manga_Author");

            migrationBuilder.DropForeignKey(
                name: "FK_Manga_Genre_Genre_GenresId",
                table: "Manga_Genre");

            migrationBuilder.RenameColumn(
                name: "GenresId",
                table: "Manga_Genre",
                newName: "GenreId");

            migrationBuilder.RenameColumn(
                name: "AuthorsId",
                table: "Manga_Author",
                newName: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Manga_Author_Author_AuthorId",
                table: "Manga_Author",
                column: "AuthorId",
                principalTable: "Author",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Manga_Genre_Genre_GenreId",
                table: "Manga_Genre",
                column: "GenreId",
                principalTable: "Genre",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manga_Author_Author_AuthorId",
                table: "Manga_Author");

            migrationBuilder.DropForeignKey(
                name: "FK_Manga_Genre_Genre_GenreId",
                table: "Manga_Genre");

            migrationBuilder.RenameColumn(
                name: "GenreId",
                table: "Manga_Genre",
                newName: "GenresId");

            migrationBuilder.RenameColumn(
                name: "AuthorId",
                table: "Manga_Author",
                newName: "AuthorsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Manga_Author_Author_AuthorsId",
                table: "Manga_Author",
                column: "AuthorsId",
                principalTable: "Author",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Manga_Genre_Genre_GenresId",
                table: "Manga_Genre",
                column: "GenresId",
                principalTable: "Genre",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
