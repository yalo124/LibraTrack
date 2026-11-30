using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationCopyId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CopyId",
                table: "Reservations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CopyId",
                table: "Reservations",
                column: "CopyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_BookCopies_CopyId",
                table: "Reservations",
                column: "CopyId",
                principalTable: "BookCopies",
                principalColumn: "CopyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_BookCopies_CopyId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_CopyId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CopyId",
                table: "Reservations");
        }
    }
}
