using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Uow;
using Solnet.Rpc;
using Solnet.Rpc.Types;
namespace MineSol.Backend.Services.BackgroundServices
{

    public sealed class WithdrawConfirmationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<WithdrawConfirmationWorker> _logger;
        private readonly IRpcClient _rpcClient;

        public WithdrawConfirmationWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<WithdrawConfirmationWorker> logger,
            IOptions<SolanaOptions> options)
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
                    await ProcessPendingWithdrawsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while confirming withdraws.");
                }

                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }

        private async Task ProcessPendingWithdrawsAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var uow = scope.ServiceProvider.GetRequiredService<IUow>();

            var withdrawRepository = uow.GetRepository<Withdraw>();
            var userRepository = uow.GetRepository<UserInfo>();

            var pendingWithdraws = await withdrawRepository.GetAllByFilter(
                x => !x.IsConfirmed &&
                     !x.IsFailed &&
                     x.TransactionSignature != null &&
                     x.LastValidBlockHeight != null,
                true);

            if (pendingWithdraws == null || pendingWithdraws.Count == 0)
                return;

            var currentBlockHeightResponse = await _rpcClient.GetBlockHeightAsync(Commitment.Confirmed);
            if (!currentBlockHeightResponse.WasSuccessful || currentBlockHeightResponse.Result == null)
                return;

            ulong currentBlockHeight = currentBlockHeightResponse.Result;

            foreach (var withdraw in pendingWithdraws)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var statusResponse = await _rpcClient.GetSignatureStatusesAsync(
                    new List<string> { withdraw.TransactionSignature! });

                if (!statusResponse.WasSuccessful || statusResponse.Result?.Value == null)
                    continue;

                var status = statusResponse.Result.Value.FirstOrDefault();

                if (status != null)
                {
                    if (status.ConfirmationStatus == "confirmed" || status.ConfirmationStatus == "finalized")
                    {
                        if (status.Error == null)
                        {
                            var user = await userRepository.GetByFilter(x=>x.Id == withdraw.UserInfoId, true);
                            if (user != null)
                            {
                                if ((ulong)user.TotalFreeMined >= withdraw.WithdrawAmount)
                                {
                                    user.TotalFreeMined -= (long)withdraw.WithdrawAmount;
                                }
                                else
                                {
                                    user.TotalFreeMined = 0;
                                }

                                withdraw.IsConfirmed = true;

                                //withdrawRepository.Update(withdraw, withdraw);
                                //userRepository.Update(user, user);

                                await uow.SaveChangesAsync();
                            }
                        }
                        else
                        {
                            withdraw.IsFailed = true;
                            withdraw.FailureReason = "Transaction failed on-chain.";

                            //withdrawRepository.Update(withdraw, withdraw);
                            await uow.SaveChangesAsync();
                        }

                        continue;
                    }
                }

                if (currentBlockHeight >(ulong) withdraw.LastValidBlockHeight.Value)
                {
                    withdraw.IsFailed = true;
                    withdraw.FailureReason = "Transaction expired before confirmation.";

                    //withdrawRepository.Update(withdraw, withdraw);
                    await uow.SaveChangesAsync();
                }
            }
        }
    }
}
