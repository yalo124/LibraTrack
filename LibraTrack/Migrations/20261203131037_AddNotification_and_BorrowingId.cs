using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddNotification_and_BorrowingId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BorrowingId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_BorrowingId",
                table: "Notifications",
                column: "BorrowingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Borrowings_BorrowingId",
                table: "Notifications",
                column: "BorrowingId",
                principalTable: "Borrowings",
                principalColumn: "BorrowingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Borrowings_BorrowingId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_BorrowingId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "BorrowingId",
                table: "Notifications");
        }
    }
}
