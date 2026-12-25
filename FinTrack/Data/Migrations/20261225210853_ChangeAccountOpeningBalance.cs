using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinTrack.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAccountOpeningBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Accounts_OpeningBalanceInParas",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "OpeningBalanceInParas",
                table: "Accounts");

            migrationBuilder.AddColumn<decimal>(
                name: "OpeningBalance",
                table: "Accounts",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Accounts_OpeningBalance",
                table: "Accounts",
                sql: "CAST(OpeningBalance AS NUMERIC) >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Accounts_OpeningBalance",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "OpeningBalance",
                table: "Accounts");

            migrationBuilder.AddColumn<long>(
                name: "OpeningBalanceInParas",
                table: "Accounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Accounts_OpeningBalanceInParas",
                table: "Accounts",
                sql: "OpeningBalanceInParas >= 0");
        }
    }
}
