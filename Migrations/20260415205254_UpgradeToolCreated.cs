using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineSol.Backend.Migrations
{
    /// <inheritdoc />
    public partial class UpgradeToolCreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UpgradeTool",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    UserExpeditionId = table.Column<int>(type: "int", nullable: false),
                    TransactionSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpgradeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpgradeAmount = table.Column<int>(type: "int", nullable: false),
                    IsConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    LastValidBlockHeight = table.Column<long>(type: "bigint", nullable: true),
                    SwingAmount = table.Column<int>(type: "int", nullable: false),
                    IsFailed = table.Column<bool>(type: "bit", nullable: false),
                    FailureReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UpgradeTool", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UpgradeTool_UserExpeditions_UserExpeditionId",
                        column: x => x.UserExpeditionId,
                        principalTable: "UserExpeditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UpgradeTool_UserInfos_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UpgradeTool_UserExpeditionId",
                table: "UpgradeTool",
                column: "UserExpeditionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UpgradeTool_UserInfoId",
                table: "UpgradeTool",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UpgradeTool");
        }
    }
}
