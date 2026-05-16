using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_server.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserAndOrderFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RaffleResults_Users_WinnerId",
                table: "RaffleResults");

            migrationBuilder.DropIndex(
                name: "IX_RaffleResults_WinnerId",
                table: "RaffleResults");

            migrationBuilder.DropColumn(
                name: "WinnerId",
                table: "RaffleResults");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Users",
                newName: "Name");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Gifts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "TicketPrice",
                table: "Gifts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_RaffleResults_WinnerUserId",
                table: "RaffleResults",
                column: "WinnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RaffleResults_Users_WinnerUserId",
                table: "RaffleResults",
                column: "WinnerUserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RaffleResults_Users_WinnerUserId",
                table: "RaffleResults");

            migrationBuilder.DropIndex(
                name: "IX_RaffleResults_WinnerUserId",
                table: "RaffleResults");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Gifts");

            migrationBuilder.DropColumn(
                name: "TicketPrice",
                table: "Gifts");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Users",
                newName: "FullName");

            migrationBuilder.AddColumn<int>(
                name: "WinnerId",
                table: "RaffleResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_RaffleResults_WinnerId",
                table: "RaffleResults",
                column: "WinnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_RaffleResults_Users_WinnerId",
                table: "RaffleResults",
                column: "WinnerId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
