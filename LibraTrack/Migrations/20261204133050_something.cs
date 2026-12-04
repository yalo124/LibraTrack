using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class something : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103,
                column: "CoverImageUrl",
                value: "/images/CoverImage/Introduction to engineering technology.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 128,
                column: "CoverImageUrl",
                value: "/images/CoverImage/java.png");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 130,
                column: "CoverImageUrl",
                value: "/images/CoverImage/pythonprogamming.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103,
                column: "CoverImageUrl",
                value: "/images/CoverImage/");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 128,
                column: "CoverImageUrl",
                value: "/images/CoverImage/java.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 130,
                column: "CoverImageUrl",
                value: "/images/CoverImage/pythonprogamming.jpg");
        }
    }
}
