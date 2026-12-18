using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class StoreEnumsAsText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Reservations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Notifications",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "BookCopies",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 1,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 2,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 3,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 4,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 5,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 6,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 7,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 8,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 9,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 10,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 11,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 12,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 13,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 14,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 15,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 16,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 17,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 18,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 19,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 20,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 21,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 22,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 23,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 24,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 25,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 26,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 27,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 28,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 29,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 30,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 31,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 32,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 33,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 34,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 35,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 36,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 37,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 38,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 39,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 40,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 41,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 42,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 43,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 44,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 45,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 46,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 47,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 48,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 49,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 50,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 51,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 52,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 53,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 54,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 55,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 56,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 57,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 58,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 59,
                column: "Status",
                value: "Available");

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 60,
                column: "Status",
                value: "Available");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Reservations",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Notifications",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "BookCopies",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 1,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 2,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 3,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 4,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 5,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 6,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 7,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 8,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 9,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 10,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 11,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 12,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 13,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 14,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 15,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 16,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 17,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 18,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 19,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 20,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 21,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 22,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 23,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 24,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 25,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 26,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 27,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 28,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 29,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 30,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 31,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 32,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 33,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 34,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 35,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 36,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 37,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 38,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 39,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 40,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 41,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 42,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 43,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 44,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 45,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 46,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 47,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 48,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 49,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 50,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 51,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 52,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 53,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 54,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 55,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 56,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 57,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 58,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 59,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 60,
                column: "Status",
                value: 0);
        }
    }
}
