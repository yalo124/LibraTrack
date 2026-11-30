using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class FixBorriwingCopyId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowings_BookCopies_CopyId",
                table: "Borrowings");

            migrationBuilder.DropColumn(
                name: "Copy_Id",
                table: "Borrowings");

            migrationBuilder.AlterColumn<int>(
                name: "CopyId",
                table: "Borrowings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowings_BookCopies_CopyId",
                table: "Borrowings",
                column: "CopyId",
                principalTable: "BookCopies",
                principalColumn: "CopyId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowings_BookCopies_CopyId",
                table: "Borrowings");

            migrationBuilder.AlterColumn<int>(
                name: "CopyId",
                table: "Borrowings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "Copy_Id",
                table: "Borrowings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowings_BookCopies_CopyId",
                table: "Borrowings",
                column: "CopyId",
                principalTable: "BookCopies",
                principalColumn: "CopyId");
        }
    }
}
