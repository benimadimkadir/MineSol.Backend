using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineSol.Backend.Migrations
{
    /// <inheritdoc />
    public partial class WithdrawCreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "LastClaimId",
                table: "UserInfos",
                type: "decimal(20,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Withdraw",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastClaimId = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    TransactionSignature = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    WithdrawDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WithdrawAmount = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    IsConfirmed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Withdraw", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Withdraw_UserInfos_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Withdraw_TransactionSignature",
                table: "Withdraw",
                column: "TransactionSignature",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Withdraw_UserInfoId_LastClaimId",
                table: "Withdraw",
                columns: new[] { "UserInfoId", "LastClaimId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Withdraw");

            migrationBuilder.DropColumn(
                name: "LastClaimId",
                table: "UserInfos");
        }
    }
}
