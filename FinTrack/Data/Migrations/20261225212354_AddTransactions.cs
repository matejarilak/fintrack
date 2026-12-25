using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinTrack.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Categories_UserId_Id",
                table: "Categories",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Accounts_UserId_Id",
                table: "Accounts",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    AccountId = table.Column<int>(type: "INTEGER", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Kind = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    DestinationAccountId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.CheckConstraint("CK_Transactions_Amount", "CAST(Amount AS NUMERIC) > 0");
                    table.CheckConstraint("CK_Transactions_Kind", "(\r\n    Kind IN ('Income', 'Expense')\r\n    AND CategoryId IS NOT NULL\r\n    AND DestinationAccountId IS NULL\r\n)\r\nOR\r\n(\r\n    Kind = 'Transfer'\r\n    AND CategoryId IS NULL\r\n    AND DestinationAccountId IS NOT NULL\r\n    AND DestinationAccountId <> AccountId\r\n)");
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_UserId_AccountId",
                        columns: x => new { x.UserId, x.AccountId },
                        principalTable: "Accounts",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_UserId_DestinationAccountId",
                        columns: x => new { x.UserId, x.DestinationAccountId },
                        principalTable: "Accounts",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Categories_UserId_CategoryId",
                        columns: x => new { x.UserId, x.CategoryId },
                        principalTable: "Categories",
                        principalColumns: new[] { "UserId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId_AccountId",
                table: "Transactions",
                columns: new[] { "UserId", "AccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId_CategoryId",
                table: "Transactions",
                columns: new[] { "UserId", "CategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId_DestinationAccountId",
                table: "Transactions",
                columns: new[] { "UserId", "DestinationAccountId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Categories_UserId_Id",
                table: "Categories");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Accounts_UserId_Id",
                table: "Accounts");
        }
    }
}
