using Microsoft.EntityFrameworkCore;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Models;
using MineSol.Backend.Uow;
using Solnet.Wallet;
using System.Buffers.Binary;
using System.Text;
namespace MineSol.Backend.Services
{

    public sealed class SolanaGameReadService : ISolanaGameReadService
    {
        private const int AnchorDiscriminatorLength = 8;
        private const int PubkeyLength = 32;
        private const int U64Length = 8;
        private const int BoolLength = 1;
        private const int U8Length = 1;

        private readonly ISolanaRpcService _solanaRpcService;
        private readonly IConfiguration _configuration;
        private readonly IUow _uow;

        public SolanaGameReadService(
            ISolanaRpcService solanaRpcService,
            IConfiguration configuration,
            IUow uow)
        {
            _solanaRpcService = solanaRpcService;
            _configuration = configuration;
            _uow = uow;
        }

        public async Task<VaultAccountDto> GetVaultAccountAsync(CancellationToken cancellationToken = default)
        {
            string programId = GetProgramId();
            string vaultPda = FindVaultPda(programId);

            var value = await GetAccountValueAsync(vaultPda, cancellationToken);
            byte[] rawData = GetRawAccountData(value);

            var dto = DecodeVaultAccount(rawData);
            dto.Pda = vaultPda;
            dto.Lamports = value.Lamports;
            dto.OwnerProgram = value.Owner;

            return dto;
        }

        public async Task<CurrentRoundAccountDto> GetCurrentRoundAccountAsync(CancellationToken cancellationToken = default)
        {
            string programId = GetProgramId();
            string pda = FindCurrentRoundPda(programId);

            var value = await GetAccountValueAsync(pda, cancellationToken);
            byte[] rawData = GetRawAccountData(value);

            var dto = DecodeCurrentRoundAccount(rawData);
            dto.Pda = pda;
            dto.Lamports = value.Lamports;
            dto.OwnerProgram = value.Owner;
            if(programId != value.Owner)
            {
                return new CurrentRoundAccountDto();
            }
            var expeditionRepository = _uow.GetRepository<Expedition>();
            //var currentExpedition = await expeditionRepository.GetByFilter((x=> (ulong)x.ExpeditionNumber == dto.RoundId));
            var gameStateRepository = _uow.GetRepository<GameState>();
            var gameStateRoundList = await gameStateRepository.GetAll();

            //var gameState = gameStateRoundList[0];
            var gameState = await gameStateRepository.GetByFilter(x => x.Id == 1, true);
            var gameStateRound =  await (
                from gs in _uow.GetRepository<GameState>().GetQuery()
                join e in _uow.GetRepository<Expedition>().GetQuery()
                    on gs.CurrentExpeditionId equals e.Id
                select (int)e.ExpeditionNumber
            ).FirstOrDefaultAsync();
            


            //if ((int)dto.RoundId != gameStateRound)
            //{
            //    Expedition newExpedition = new Expedition {ExpeditionNumber = (int)dto.RoundId };
            //    await expeditionRepository.Create(newExpedition);
            //    await _gameService.CalculateEndedExpedition(gameStateRound);
            //    await _uow.SaveChangesAsync();
            //    var currentExpedition = await expeditionRepository.GetByFilter((x => (ulong)x.ExpeditionNumber == dto.RoundId));


            //    //GameState newGameState = new GameState { CurrentExpeditionId = currentExpedition.Id };
            //    //newGameState.CurrentExpeditionId = currentExpedition.Id;
            //    //GameState newGameState = new GameState { Id = gameState.Id, CurrentExpeditionId = currentExpedition.Id };
            //    //gameStateRepository.Update(newGameState,gameState);
            //    gameState.CurrentExpeditionId = newExpedition.Id;
            //    await _uow.SaveChangesAsync();
            //}
            return dto;
        }

        public async Task<PreviousRoundAccountDto> GetPreviousRoundAccountAsync(CancellationToken cancellationToken = default)
        {
            string programId = GetProgramId();
            string pda = FindPreviousRoundPda(programId);

            var value = await GetAccountValueAsync(pda, cancellationToken);
            byte[] rawData = GetRawAccountData(value);

            var dto = DecodePreviousRoundAccount(rawData);
            dto.Pda = pda;
            dto.Lamports = value.Lamports;
            dto.OwnerProgram = value.Owner;

            return dto;
        }

        public async Task<UserEntryAccountDto> GetUserEntryAccountAsync(
            string userPublicKey,
            CancellationToken cancellationToken = default)
        {
            string programId = GetProgramId();
            string pda = FindUserEntryPda(userPublicKey, programId);

            var value = await GetAccountValueAsync(pda, cancellationToken);
            if (value == null)
            {
                return new UserEntryAccountDto();
            }
            byte[] rawData = GetRawAccountData(value);

            var dto = DecodeUserEntryAccount(rawData);
            dto.Pda = pda;
            dto.Lamports = value.Lamports;
            dto.OwnerProgram = value.Owner;

            return dto;
        }

        private string GetProgramId()
        {
            string? programId = _configuration["Solana:ProgramId"];

            if (string.IsNullOrWhiteSpace(programId))
                throw new InvalidOperationException("Solana:ProgramId is missing.");

            return programId;
        }

        private async Task<RpcAccountValue> GetAccountValueAsync(string accountAddress, CancellationToken cancellationToken)
        {
            var rpcResponse = await _solanaRpcService.GetAccountInfoAsync(accountAddress, cancellationToken);

            if (rpcResponse?.Result?.Value is null) { return null; }
                //throw new InvalidOperationException($"Account not found: {accountAddress}");

            return rpcResponse.Result.Value;
        }

        private static byte[] GetRawAccountData(RpcAccountValue value)
        {
            if (value.Data is null || value.Data.Length == 0 || string.IsNullOrWhiteSpace(value.Data[0]))
                throw new InvalidOperationException("Account data is empty.");

            return Convert.FromBase64String(value.Data[0]);
        }

        public static string FindVaultPda(string programId)
        {
            return FindPda(programId, Encoding.UTF8.GetBytes("vault"));
        }

        public static string FindCurrentRoundPda(string programId)
        {
            return FindPda(programId, Encoding.UTF8.GetBytes("current-round"));
        }

        public static string FindPreviousRoundPda(string programId)
        {
            return FindPda(programId, Encoding.UTF8.GetBytes("previous-round"));
        }

        public static string FindUserEntryPda(string userPublicKey, string programId)
        {
            var userPk = new PublicKey(userPublicKey);

            return FindPda(
                programId,
                Encoding.UTF8.GetBytes("user-entry"),
                userPk.KeyBytes);
        }

        private static string FindPda(string programId, params byte[][] seeds)
        {
            var programPk = new PublicKey(programId);

            bool success = PublicKey.TryFindProgramAddress(
                seeds.ToList(),
                programPk,
                out PublicKey pda,
                out _);

            if (!success)
                throw new InvalidOperationException("Could not derive PDA.");

            return pda.Key;
        }

        private static VaultAccountDto DecodeVaultAccount(byte[] rawData)
        {
            int expectedLength = AnchorDiscriminatorLength + PubkeyLength + U8Length;
            EnsureMinLength(rawData, expectedLength, "Vault");

            int offset = AnchorDiscriminatorLength;

            string authority = ReadPubkey(rawData, ref offset);
            byte bump = ReadU8(rawData, ref offset);

            return new VaultAccountDto
            {
                Authority = authority,
                Bump = bump
            };
        }

        private static CurrentRoundAccountDto DecodeCurrentRoundAccount(byte[] rawData)
        {
            int expectedLength =
                AnchorDiscriminatorLength +
                U64Length +   // round_id
                U8Length +    // status
                U64Length +   // global_counter
                U64Length +   // total_collected_lamports
                U8Length;     // bump

            EnsureMinLength(rawData, expectedLength, "CurrentRound");

            int offset = AnchorDiscriminatorLength;

            ulong roundId = ReadU64(rawData, ref offset);
            byte status = ReadU8(rawData, ref offset);
            ulong globalCounter = ReadU64(rawData, ref offset);
            ulong totalCollectedLamports = ReadU64(rawData, ref offset);
            byte bump = ReadU8(rawData, ref offset);

            return new CurrentRoundAccountDto
            {
                RoundId = roundId,
                Status = status,
                StatusText = GetRoundStatusText(status),
                GlobalCounter = globalCounter,
                TotalCollectedLamports = totalCollectedLamports,
                Bump = bump
            };
        }

        private static PreviousRoundAccountDto DecodePreviousRoundAccount(byte[] rawData)
        {
            int expectedLength =
                AnchorDiscriminatorLength +
                U64Length +    // round_id
                U8Length +     // status
                U64Length +    // global_counter
                U64Length +    // total_collected_lamports
                U64Length +    // prize_lamports
                PubkeyLength + // randomness_account
                U64Length +    // commit_slot
                U64Length +    // winning_counter
                BoolLength +   // prize_claimed
                U8Length;      // bump

            EnsureMinLength(rawData, expectedLength, "PreviousRound");

            int offset = AnchorDiscriminatorLength;

            ulong roundId = ReadU64(rawData, ref offset);
            byte status = ReadU8(rawData, ref offset);
            ulong globalCounter = ReadU64(rawData, ref offset);
            ulong totalCollectedLamports = ReadU64(rawData, ref offset);
            ulong prizeLamports = ReadU64(rawData, ref offset);
            string randomnessAccount = ReadPubkey(rawData, ref offset);
            ulong commitSlot = ReadU64(rawData, ref offset);
            ulong winningCounter = ReadU64(rawData, ref offset);
            bool prizeClaimed = ReadBool(rawData, ref offset);
            byte bump = ReadU8(rawData, ref offset);

            return new PreviousRoundAccountDto
            {
                RoundId = roundId,
                Status = status,
                StatusText = GetRoundStatusText(status),
                GlobalCounter = globalCounter,
                TotalCollectedLamports = totalCollectedLamports,
                PrizeLamports = prizeLamports,
                RandomnessAccount = randomnessAccount,
                CommitSlot = commitSlot,
                WinningCounter = winningCounter,
                PrizeClaimed = prizeClaimed,
                Bump = bump
            };
        }

        private static UserEntryAccountDto DecodeUserEntryAccount(byte[] rawData)
        {
            int expectedLength =
                AnchorDiscriminatorLength +
                PubkeyLength + // user
                U64Length +    // round_id
                U64Length +    // start_range
                U64Length +    // end_range
                U64Length +    // increments_bought
                BoolLength +   // claimed
                U64Length+     //last_claim_id
                U8Length;      // bump

            EnsureMinLength(rawData, expectedLength, "UserEntry");

            int offset = AnchorDiscriminatorLength;

            string user = ReadPubkey(rawData, ref offset);
            ulong roundId = ReadU64(rawData, ref offset);
            ulong startRange = ReadU64(rawData, ref offset);
            ulong endRange = ReadU64(rawData, ref offset);
            ulong incrementsBought = ReadU64(rawData, ref offset);
            bool claimed = ReadBool(rawData, ref offset);
            ulong lastClaimId = ReadU64(rawData,ref offset);
            byte bump = ReadU8(rawData, ref offset);

            return new UserEntryAccountDto
            {
                User = user,
                RoundId = roundId,
                StartRange = startRange,
                EndRange = endRange,
                IncrementsBought = incrementsBought,
                Claimed = claimed,
                LastClaimId = lastClaimId,
                Bump = bump
            };
        }

        private static string ReadPubkey(byte[] data, ref int offset)
        {
            byte[] bytes = data.Skip(offset).Take(PubkeyLength).ToArray();
            offset += PubkeyLength;
            return new PublicKey(bytes).Key;
        }

        private static ulong ReadU64(byte[] data, ref int offset)
        {
            ulong value = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(offset, U64Length));
            offset += U64Length;
            return value;
        }

        private static byte ReadU8(byte[] data, ref int offset)
        {
            byte value = data[offset];
            offset += U8Length;
            return value;
        }

        private static bool ReadBool(byte[] data, ref int offset)
        {
            bool value = data[offset] != 0;
            offset += BoolLength;
            return value;
        }

        private static void EnsureMinLength(byte[] data, int expectedLength, string accountName)
        {
            if (data.Length < expectedLength)
                throw new InvalidOperationException($"{accountName} account data is shorter than expected.");
        }

        private static string GetRoundStatusText(byte status)
        {
            return status switch
            {
                0 => "Open",
                1 => "Drawing",
                2 => "Resolved",
                _ => "Unknown"
            };
        }

        public async Task<bool> IsUserWinner(string userPublicKey, CancellationToken cancellationToken)
        {
            var userAccountData = await GetUserEntryAccountAsync(userPublicKey,cancellationToken);
            if (userAccountData == null)
            {
                return false;
            }
            var previousRoundAccountData = await GetPreviousRoundAccountAsync();
            if (userAccountData.RoundId==previousRoundAccountData.RoundId && previousRoundAccountData.WinningCounter >= userAccountData.StartRange && previousRoundAccountData.WinningCounter < userAccountData.EndRange)
            {
                return true;
            }
            return false;
        }
    }
}
