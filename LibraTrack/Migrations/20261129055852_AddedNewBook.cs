using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddedNewBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Author", "CategoryId", "CoverImageUrl", "Description", "ISBN", "IsDeleted", "IsFeatured", "PublicationYear", "Publisher", "Title" },
                values: new object[] { 103, "Boisy G. Pitre", 1, null, null, "978-0-134-04470-5", false, true, null, null, "Swift for Beginners" });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "CopyId", "Barcode", "BookId", "Branch", "IsDeleted", "Status" },
                values: new object[] { 103, "LIB-0006", 103, "Main", false, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103);
        }
    }
}
