using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Uow;
using Solnet.Rpc;
using Solnet.Rpc.Types;
using System.Runtime.InteropServices;

namespace MineSol.Backend.Services.BackgroundServices
{

        public sealed class UpgradeToolConfirmationWorker : BackgroundService
        {
            private readonly IServiceScopeFactory _scopeFactory;
            private readonly ILogger<WithdrawConfirmationWorker> _logger;
            private readonly IRpcClient _rpcClient;

        public UpgradeToolConfirmationWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<WithdrawConfirmationWorker> logger,
            IOptions<SolanaOptions> options
            )
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _rpcClient = ClientFactory.GetClient(options.Value.RpcUrl);

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await ProcessPendingUpgradesAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error while confirming withdraws.");
                    }

                    await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
                }
            }

            private async Task ProcessPendingUpgradesAsync(CancellationToken cancellationToken)
            {
                using var scope = _scopeFactory.CreateScope();
                var uow = scope.ServiceProvider.GetRequiredService<IUow>();
            var _userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            var _referralService = scope.ServiceProvider.GetRequiredService<IReferralService>();
                var upgradeToolRepository = uow.GetRepository<UpgradeTool>();
                var userRepository = uow.GetRepository<UserInfo>();

                var pendingUpgradeTools = await upgradeToolRepository.GetAllByFilter(
                    x => !x.IsConfirmed &&
                         !x.IsFailed &&
                         x.TransactionSignature != null &&
                         x.LastValidBlockHeight != null,
                    true);

                if (pendingUpgradeTools == null || pendingUpgradeTools.Count == 0)
                    return;

                var currentBlockHeightResponse = await _rpcClient.GetBlockHeightAsync(Commitment.Confirmed);
                if (!currentBlockHeightResponse.WasSuccessful || currentBlockHeightResponse.Result == null)
                    return;

                ulong currentBlockHeight = currentBlockHeightResponse.Result;

                foreach (var upgradeTool in pendingUpgradeTools)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var statusResponse = await _rpcClient.GetSignatureStatusesAsync(
                        new List<string> { upgradeTool.TransactionSignature! });

                    if (!statusResponse.WasSuccessful || statusResponse.Result?.Value == null)
                        continue;

                    var status = statusResponse.Result.Value.FirstOrDefault();

                    if (status != null)
                    {
                        if (status.ConfirmationStatus == "confirmed" || status.ConfirmationStatus == "finalized")
                        {
                            if (status.Error == null)
                            {
                                
                                var userInfo = await userRepository.GetByFilter(x => x.Id == upgradeTool.UserInfoId, true);
                            //var userExpeditionRepository = uow.GetRepository<UserExpedition>();

                            //var userExpedition = await userExpeditionRepository.GetByFilter(x=>x.Id==upgradeTool.UserExpeditionId);
                            //var expeditionNumber = userExpedition.
                            var result = await upgradeToolRepository
                                .GetQuery()
                                .Where(x => x.Id == upgradeTool.Id)
                                .Select(x => new
                                {
                                    x.Id,
                                    x.UpgradeAmount,
                                    x.TransactionSignature,
                                    ExpeditionNumber = x.UserExpedition.Expedition.ExpeditionNumber
                                })
                                .FirstOrDefaultAsync();
                            var expeditionNumber = result?.ExpeditionNumber;
                            var pdaVerification = await _userService.VerifyBuyByUserEntryStateAsync(userInfo.PublicKey,(ulong)upgradeTool.UpgradeAmount,(ulong)expeditionNumber);
                            if (userInfo != null && pdaVerification)
                                {
                                    var userExpeditionRepository = uow.GetRepository<UserExpedition>();
                                    var userExpedition = await userExpeditionRepository.GetByFilter(x=>x.Id == upgradeTool.UserExpeditionId,true);
                                    if (userExpedition != null)
                                    {
                                        userExpedition.ToolUpgradeAmount = upgradeTool.UpgradeAmount;
                                        userInfo.ToolUpgradeAmount = upgradeTool.UpgradeAmount;
                                        userInfo.Swings += upgradeTool.SwingAmount;
                                        userExpedition.SwingCount += upgradeTool.SwingAmount;

                                        
                                        
                                    }
                                    //if ((ulong)user.TotalFreeMined >= withdraw.WithdrawAmount)
                                    //{
                                    //    user.TotalFreeMined -= (long)withdraw.WithdrawAmount;
                                    //}
                                    //else
                                    //{
                                    //    user.TotalFreeMined = 0;
                                    //}

                                    upgradeTool.IsConfirmed = true;

                                //withdrawRepository.Update(withdraw, withdraw);
                                //userRepository.Update(user, user);
                                //                                await uow.ExecuteSqlInterpolatedAsync(
                                //$"UPDATE Expeditions SET TotalSwings = TotalSwings + {upgradeTool.SwingAmount} WHERE Id = {userExpedition.ExpeditionId}");
                                await uow.ExecuteSqlInterpolatedAsync(
                                    $@"UPDATE ""Expeditions""
                                    SET ""TotalSwings"" = ""TotalSwings"" + {upgradeTool.SwingAmount}
                                    WHERE ""Id"" = {userExpedition.ExpeditionId}");
                                await _referralService.ProcessReferralRewardAsync(userInfo.PublicKey, upgradeTool.UpgradeAmount, upgradeTool.TransactionSignature);

                                await uow.SaveChangesAsync();
                                }
                            }
                            //else
                            //{
                            //    withdraw.IsFailed = true;
                            //    withdraw.FailureReason = "Transaction failed on-chain.";

                            //    //withdrawRepository.Update(withdraw, withdraw);
                            //    await uow.SaveChangesAsync();
                            //}

                            continue;
                        }
                    }

                    if (currentBlockHeight > (ulong)upgradeTool.LastValidBlockHeight.Value)
                    {
                        upgradeTool.IsFailed = true;
                        upgradeTool.FailureReason = "Transaction expired before confirmation.";

                        //withdrawRepository.Update(withdraw, withdraw);
                        await uow.SaveChangesAsync();
                    }
                }
            }
        }
    }


