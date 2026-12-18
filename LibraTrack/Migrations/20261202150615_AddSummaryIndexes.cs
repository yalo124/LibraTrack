using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddSummaryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_BookId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_UserId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_UserId",
                table: "Borrowings");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_BookId_Status_ReservedDate",
                table: "Reservations",
                columns: new[] { "BookId", "Status", "ReservedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Status_ExpiryDate",
                table: "Reservations",
                columns: new[] { "Status", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId_Status",
                table: "Reservations",
                columns: new[] { "UserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BorrowDate",
                table: "Borrowings",
                column: "BorrowDate");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_ReturnDate_DueDate",
                table: "Borrowings",
                columns: new[] { "ReturnDate", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_UserId_ReturnDate",
                table: "Borrowings",
                columns: new[] { "UserId", "ReturnDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_BookId_Status_ReservedDate",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_Status_ExpiryDate",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_UserId_Status",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_BorrowDate",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_ReturnDate_DueDate",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_UserId_ReturnDate",
                table: "Borrowings");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_BookId",
                table: "Reservations",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId",
                table: "Reservations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_UserId",
                table: "Borrowings",
                column: "UserId");
        }
    }
}
