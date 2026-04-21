using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineSol.Backend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWithdraw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Withdraw_TransactionSignature",
                table: "Withdraw");

            migrationBuilder.RenameColumn(
                name: "LastClaimId",
                table: "Withdraw",
                newName: "ClaimId");

            migrationBuilder.RenameIndex(
                name: "IX_Withdraw_UserInfoId_LastClaimId",
                table: "Withdraw",
                newName: "IX_Withdraw_UserInfoId_ClaimId");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionSignature",
                table: "Withdraw",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "Withdraw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFailed",
                table: "Withdraw",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "LastValidBlockHeight",
                table: "Withdraw",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Withdraw_TransactionSignature",
                table: "Withdraw",
                column: "TransactionSignature",
                unique: true,
                filter: "[TransactionSignature] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Withdraw_TransactionSignature",
                table: "Withdraw");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "Withdraw");

            migrationBuilder.DropColumn(
                name: "IsFailed",
                table: "Withdraw");

            migrationBuilder.DropColumn(
                name: "LastValidBlockHeight",
                table: "Withdraw");

            migrationBuilder.RenameColumn(
                name: "ClaimId",
                table: "Withdraw",
                newName: "LastClaimId");

            migrationBuilder.RenameIndex(
                name: "IX_Withdraw_UserInfoId_ClaimId",
                table: "Withdraw",
                newName: "IX_Withdraw_UserInfoId_LastClaimId");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionSignature",
                table: "Withdraw",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Withdraw_TransactionSignature",
                table: "Withdraw",
                column: "TransactionSignature",
                unique: true);
        }
    }
}
