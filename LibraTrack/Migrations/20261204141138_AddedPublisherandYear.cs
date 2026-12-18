using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddedPublisherandYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 101,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2009, "PHI Learning Pvt. Ltd." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 102,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2023, "Cengage Learning" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2013, "Pearson" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 104,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2023, "Pearson" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 105,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2013, "CreateSpace Independent Publishing Platform" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 106,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2025, "Wiley" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 107,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2022, "CRC Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 108,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2019, "Khanna Publishing House" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 109,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2018, "Khanna Publishing House" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 110,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2025, "Goodheart-Willcox" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 111,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2024, "Wiley" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 112,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2021, "Rubicon Publications" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 113,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2022, "Pearson Education Limited" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 114,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2022, "Cengage Learning" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 115,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2021, "Addison-Wesley Professional" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 116,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2026, "Technotech Publishing" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 117,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2019, "Independently published" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 118,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2018, "Addison-Wesley Professional / Pearson" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 119,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2019, "Independently published" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 120,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2022, "States Academic Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 121,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2009, "MIT Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 122,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2011, "Cengage Learning / Course Technology Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 123,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2019, "Faber Publishing" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 124,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2019, "Raspberry Pi Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 125,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2024, "Addison-Wesley Professional" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 126,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2024, "Toronto Academic Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 127,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2018, "No Starch Press" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 128,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2021, "Faber Publishing" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 129,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { 2023, "J. Ross Publishing" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 130,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { true, 2021, "Faber Publishing" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 101,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 102,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 104,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 105,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 106,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 107,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 108,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 109,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 110,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 111,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 112,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 113,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 114,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 115,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 116,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 117,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 118,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 119,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 120,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 121,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 122,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 123,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 124,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 125,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 126,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 127,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 128,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 129,
                columns: new[] { "PublicationYear", "Publisher" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 130,
                columns: new[] { "IsFeatured", "PublicationYear", "Publisher" },
                values: new object[] { false, null, null });
        }
    }
}
