using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineSol.Backend.Migrations
{
    /// <inheritdoc />
    public partial class ReferralBalanceRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "ReferralBalances");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "ReferralBalances",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "ReferralBalances");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "ReferralBalances",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);
        }
    }
}
