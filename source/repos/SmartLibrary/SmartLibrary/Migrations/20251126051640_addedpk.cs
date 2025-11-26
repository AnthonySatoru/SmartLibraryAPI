using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLibrary.Migrations
{
    /// <inheritdoc />
    public partial class addedpk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Users",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Loans",
                newName: "LoanId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Fines",
                newName: "FineId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Books",
                newName: "BookID");

            migrationBuilder.AlterColumn<int>(
                name: "FacultyId",
                table: "Users",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FineId",
                table: "Loans",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FineId",
                table: "Loans");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "LoanId",
                table: "Loans",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "FineId",
                table: "Fines",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "BookID",
                table: "Books",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "FacultyId",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
