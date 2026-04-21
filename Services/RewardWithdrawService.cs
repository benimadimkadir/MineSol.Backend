using Microsoft.Extensions.Options;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Uow;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using Org.BouncyCastle.Utilities.Encoders;
//using SimpleBase;
using Solnet.Rpc;
using Solnet.Rpc.Builders;
using Solnet.Rpc.Models;
using Solnet.Wallet;
using System.Security.Cryptography;
using System.Text;
namespace MineSol.Backend.Services
{
    public sealed class RewardWithdrawService : IRewardWithdrawService
    {
        private static readonly PublicKey SystemProgramId = new("11111111111111111111111111111111");

        private readonly IRpcClient _rpcClient;
        private readonly SolanaOptions _options;
        private readonly Account _authorityAccount;
        private readonly PublicKey _programId;
        private readonly IUow _uow;
        private readonly IConfiguration _configuration;

        //private readonly IMiningRewardRepository _miningRewardRepository;

        public RewardWithdrawService(
            IOptions<SolanaOptions> options,
            //IMiningRewardRepository miningRewardRepository,
            IUow uow,
            IConfiguration configuration)
        {
            _options = options.Value;
            _rpcClient = ClientFactory.GetClient(_options.RpcUrl);
            _authorityAccount = Account.FromSecretKey(_options.AuthoritySecretKeyBase58);
            _programId = new PublicKey(_options.ProgramId);
            //_miningRewardRepository = miningRewardRepository;
            _uow = uow;
            _configuration = configuration;
        }

        public async Task<CreateFreeRewardWithdrawResponse> CreateFreeRewardWithdrawAsync(
            string userPublicKey,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userPublicKey))
                throw new ArgumentException("User public key is required.", nameof(userPublicKey));

            var userPk = new PublicKey(userPublicKey);

            // 1) Read off-chain reward state
            // Replace this with your own DB query logic.
            var userInfoRepository = _uow.GetRepository<UserInfo>();
            var userInfo = await  userInfoRepository.GetByFilter(x=>x.PublicKey == userPublicKey,true);
            //OffChainWithdrawApproval approval =
                //await _miningRewardRepository.GetWithdrawApprovalAsync(userPublicKey, cancellationToken);

            if (userInfo == null || userInfo.TotalFreeMined < long.Parse(_configuration["Solana:WithdrawLimit"]))
                throw new InvalidOperationException("No withdrawable free mining reward found.");

            ulong amountLamports = (ulong)userInfo.TotalFreeMined;
            ulong claimId = userInfo.LastClaimId + 1;


            // 2) Derive PDAs from your current Anchor seeds
            //var vaultPda = DerivePda(
            //    new[] { Encoding.UTF8.GetBytes("vault") },
            //    _programId);

            //var userEntryPda = DerivePda(
            //    new[]
            //    {
            //    Encoding.UTF8.GetBytes("user-entry"),
            //    userPk.KeyBytes
            //    },
            //    _programId);
            var vaultPda = DerivePda(
    Encoding.UTF8.GetBytes("vault"));

            var userEntryPda = DerivePda(
                Encoding.UTF8.GetBytes("user-entry"),
                userPk.KeyBytes);

            // 3) Build Anchor instruction data
            byte[] instructionData = BuildWithdrawFreeMinedRewardsData(amountLamports, claimId);

            // 4) Build instruction with account order matching your Accounts struct
            var instruction = new TransactionInstruction
            {
                ProgramId = _programId.KeyBytes,
                Keys = new List<AccountMeta>
            {
                // user: Signer, mut
                AccountMeta.Writable(userPk, true),

                // authority: Signer, mut
                AccountMeta.Writable(_authorityAccount.PublicKey, true),

                // vault: mut
                AccountMeta.Writable(vaultPda, false),

                // user_entry: mut
                AccountMeta.Writable(userEntryPda, false),

                // system_program
                AccountMeta.ReadOnly(SystemProgramId, false)
            },
                Data = instructionData
            };

            // 5) Recent blockhash
            var latestBlockhash = await _rpcClient.GetLatestBlockHashAsync();
            if (!latestBlockhash.WasSuccessful || latestBlockhash.Result is null)
                throw new InvalidOperationException("Could not fetch recent blockhash.");

            string blockhash = latestBlockhash.Result.Value.Blockhash;
            ulong lastValidBlockHeight = latestBlockhash.Result.Value.LastValidBlockHeight;

            // 6) Build message with USER as fee payer
            byte[] messageBytes = new TransactionBuilder()
                .SetRecentBlockHash(blockhash)
                .SetFeePayer(userPk)
                .AddInstruction(instruction)
                .CompileMessage();

            // 7) Sign compiled message with authority only
            byte[] authoritySignature = _authorityAccount.Sign(messageBytes);

            // 8) Reserve / mark this claim in DB so the same claim_id is not reissued
            //await _miningRewardRepository.MarkWithdrawMessageIssuedAsync(
            //    userPublicKey,
            //    claimId,
            //    amountLamports,
            //    cancellationToken);
            var withdrawRepositoty = _uow.GetRepository<Withdraw>();
            Withdraw newWithdraw = new Withdraw { UserInfoId=userInfo.Id,WithdrawAmount=amountLamports,WithdrawDate=DateTime.UtcNow,ClaimId=claimId};
            await withdrawRepositoty.Create(newWithdraw);
            userInfo.LastClaimId += 1;
            await _uow.SaveChangesAsync();
            return new CreateFreeRewardWithdrawResponse
            {
                MessageBase64 = Convert.ToBase64String(messageBytes),
                AuthoritySignatureBase64 = Convert.ToBase64String(authoritySignature),
                RecentBlockhash = blockhash,
                AmountLamports = amountLamports,
                ClaimId = claimId,
                UserPublicKey = userPk.Key,
                AuthorityPublicKey = _authorityAccount.PublicKey.Key,
                VaultPda = vaultPda.Key,
                UserEntryPda = userEntryPda.Key,
                ProgramId = _programId.Key,
                LastValidBlockHeight = lastValidBlockHeight,
            };
        }

        private static byte[] BuildWithdrawFreeMinedRewardsData(ulong amountLamports, ulong claimId)
        {
            byte[] discriminator = GetAnchorInstructionDiscriminator("withdraw_free_mined_rewards");

            byte[] amountBytes = BitConverter.GetBytes(amountLamports);
            byte[] claimIdBytes = BitConverter.GetBytes(claimId);

            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(amountBytes);
                Array.Reverse(claimIdBytes);
            }

            byte[] data = new byte[8 + 8 + 8];
            Buffer.BlockCopy(discriminator, 0, data, 0, 8);
            Buffer.BlockCopy(amountBytes, 0, data, 8, 8);
            Buffer.BlockCopy(claimIdBytes, 0, data, 16, 8);

            return data;
        }

        private static byte[] GetAnchorInstructionDiscriminator(string instructionName)
        {
            byte[] input = Encoding.UTF8.GetBytes($"global:{instructionName}");
            byte[] hash = SHA256.HashData(input);
            return hash[..8];
        }

        //    private PublicKey DerivePda(byte[][] seeds, PublicKey programId)
        //    {
        //        PublicKey.TryFindProgramAddress(
        //new List<byte[]>
        //{
        //    Encoding.UTF8.GetBytes("vault")
        //},
        //_programId,
        //out PublicKey vaultPda,
        //out byte vaultBump);
        //        return vaultPda;
        //    }
        private PublicKey DerivePda(params byte[][] seeds)
        {
            if (!PublicKey.TryFindProgramAddress(
                seeds.ToList(),
                _programId,
                out PublicKey pda,
                out _))
            {
                throw new InvalidOperationException("Could not derive PDA.");
            }

            return pda;
        }

        public async Task<bool> AddWithdrawSignature(string publicKey, ulong claimId, string signature)
        {
            var withdrawRepository = _uow.GetRepository<Withdraw>();
            var userInfoRepository = _uow.GetRepository<UserInfo>();
            var userInfo = await userInfoRepository.GetByFilter(x=>x.PublicKey==publicKey);
            var withdraw = await withdrawRepository.GetByFilter(x=>x.UserInfoId == userInfo.Id && x.ClaimId == claimId,true);
            if (withdraw == null || userInfo == null) {
                return false;
            }
            withdraw.TransactionSignature = signature;
            await _uow.SaveChangesAsync();
            return true;
        }
        public async Task MarkWithdrawBroadcastedAsync(
    string userPublicKey,
    ulong claimId,
    string transactionSignature,
    long lastValidBlockHeight,
    CancellationToken cancellationToken = default)
        {
            var withdrawRepository = _uow.GetRepository<Withdraw>();
            var userRepository = _uow.GetRepository<UserInfo>();

            var user = await userRepository.GetByFilter(x => x.PublicKey == userPublicKey, true);
            if (user == null)
                throw new InvalidOperationException("User not found.");

            var withdraw = await withdrawRepository.GetByFilter(
                x => x.UserInfoId == user.Id && x.ClaimId == claimId,
                true);

            if (withdraw == null)
                throw new InvalidOperationException("Pending withdraw not found.");

            withdraw.TransactionSignature = transactionSignature;
            withdraw.LastValidBlockHeight = lastValidBlockHeight;

            //withdrawRepository.Update(withdraw, withdraw);
            await _uow.SaveChangesAsync();
        }
    }
}
