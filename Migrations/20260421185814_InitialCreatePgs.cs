using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MineSol.Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreatePgs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PublicKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ReferredByUserId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppUsers_AppUsers_ReferredByUserId",
                        column: x => x.ReferredByUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Expeditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExpeditionNumber = table.Column<int>(type: "integer", nullable: false),
                    TotalTreasureLamports = table.Column<long>(type: "bigint", nullable: false),
                    WinnerPrizeLamports = table.Column<long>(type: "bigint", nullable: false),
                    SharedRewardPoolLamports = table.Column<long>(type: "bigint", nullable: false),
                    TotalSwings = table.Column<int>(type: "integer", nullable: false),
                    RandomnessRevealed = table.Column<bool>(type: "boolean", nullable: false),
                    RewardsDistributed = table.Column<bool>(type: "boolean", nullable: false),
                    StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expeditions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CurrentExpeditionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameStates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PublicKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalFreeMined = table.Column<long>(type: "bigint", nullable: false),
                    Swings = table.Column<int>(type: "integer", nullable: false),
                    Expedition = table.Column<int>(type: "integer", nullable: false),
                    ToolUpgradeAmount = table.Column<int>(type: "integer", nullable: false),
                    LastSwingTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastClaimId = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInfos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReferralBalances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PendingAmount = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: false),
                    ConfirmedAmount = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: false),
                    PaidAmount = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalReferral = table.Column<long>(type: "bigint", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferralBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferralBalances_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReferralRewardEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReferrerUserId = table.Column<int>(type: "integer", nullable: false),
                    ReferredUserId = table.Column<int>(type: "integer", nullable: false),
                    Source = table.Column<int>(type: "integer", nullable: false),
                    SourceReference = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TriggerAmount = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    RewardAmount = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConfirmedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PaidAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferralRewardEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferralRewardEvents_AppUsers_ReferredUserId",
                        column: x => x.ReferredUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReferralRewardEvents_AppUsers_ReferrerUserId",
                        column: x => x.ReferrerUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserExpeditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserInfoId = table.Column<int>(type: "integer", nullable: false),
                    ExpeditionId = table.Column<int>(type: "integer", nullable: false),
                    PublicKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SwingCount = table.Column<int>(type: "integer", nullable: false),
                    SharedRewardLamports = table.Column<long>(type: "bigint", nullable: false),
                    IsWinner = table.Column<bool>(type: "boolean", nullable: false),
                    ToolUpgradeAmount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserExpeditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserExpeditions_Expeditions_ExpeditionId",
                        column: x => x.ExpeditionId,
                        principalTable: "Expeditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserExpeditions_UserInfos_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Withdraw",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClaimId = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    UserInfoId = table.Column<int>(type: "integer", nullable: false),
                    TransactionSignature = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    WithdrawDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    WithdrawAmount = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    IsConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    LastValidBlockHeight = table.Column<long>(type: "bigint", nullable: true),
                    IsFailed = table.Column<bool>(type: "boolean", nullable: false),
                    FailureReason = table.Column<string>(type: "text", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "UpgradeTool",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserInfoId = table.Column<int>(type: "integer", nullable: false),
                    UserExpeditionId = table.Column<int>(type: "integer", nullable: false),
                    TransactionSignature = table.Column<string>(type: "text", nullable: true),
                    UpgradeDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpgradeAmount = table.Column<int>(type: "integer", nullable: false),
                    IsConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    LastValidBlockHeight = table.Column<long>(type: "bigint", nullable: true),
                    SwingAmount = table.Column<int>(type: "integer", nullable: false),
                    IsFailed = table.Column<bool>(type: "boolean", nullable: false),
                    FailureReason = table.Column<string>(type: "text", nullable: true)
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
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_PublicKey",
                table: "AppUsers",
                column: "PublicKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_ReferredByUserId",
                table: "AppUsers",
                column: "ReferredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Expeditions_ExpeditionNumber",
                table: "Expeditions",
                column: "ExpeditionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferralBalances_UserId",
                table: "ReferralBalances",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferralRewardEvents_ReferredUserId",
                table: "ReferralRewardEvents",
                column: "ReferredUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralRewardEvents_ReferrerUserId",
                table: "ReferralRewardEvents",
                column: "ReferrerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralRewardEvents_Source_SourceReference",
                table: "ReferralRewardEvents",
                columns: new[] { "Source", "SourceReference" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UpgradeTool_UserExpeditionId",
                table: "UpgradeTool",
                column: "UserExpeditionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UpgradeTool_UserInfoId",
                table: "UpgradeTool",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_UserExpeditions_ExpeditionId",
                table: "UserExpeditions",
                column: "ExpeditionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserExpeditions_PublicKey",
                table: "UserExpeditions",
                column: "PublicKey");

            migrationBuilder.CreateIndex(
                name: "IX_UserExpeditions_UserInfoId_ExpeditionId",
                table: "UserExpeditions",
                columns: new[] { "UserInfoId", "ExpeditionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserInfos_PublicKey",
                table: "UserInfos",
                column: "PublicKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Withdraw_TransactionSignature",
                table: "Withdraw",
                column: "TransactionSignature",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Withdraw_UserInfoId_ClaimId",
                table: "Withdraw",
                columns: new[] { "UserInfoId", "ClaimId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameStates");

            migrationBuilder.DropTable(
                name: "ReferralBalances");

            migrationBuilder.DropTable(
                name: "ReferralRewardEvents");

            migrationBuilder.DropTable(
                name: "UpgradeTool");

            migrationBuilder.DropTable(
                name: "Withdraw");

            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "UserExpeditions");

            migrationBuilder.DropTable(
                name: "Expeditions");

            migrationBuilder.DropTable(
                name: "UserInfos");
        }
    }
}
