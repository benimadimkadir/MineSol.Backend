//using Solnet.Wallet;
//using Solnet.Wallet.Utilities;
//namespace MineSol.Backend.Services
//{
//    public sealed class SolanaPdaService
//    {
//        private readonly IConfiguration _configuration;

//        public SolanaPdaService(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        public string FindUserDataPda(string userPublicKey)
//        {
//            string? programId = _configuration["Solana:ProgramId"];

//            if (string.IsNullOrWhiteSpace(programId))
//                throw new InvalidOperationException("Solana:ProgramId is missing.");

//            var userPk = new PublicKey(userPublicKey);
//            var programPk = new PublicKey(programId);

//            var result = AddressExtensions.FindProgramAddress(
//                new List<byte[]>
//                {
//                System.Text.Encoding.UTF8.GetBytes("user-entry"),
//                userPk.KeyBytes
//                },
//                programPk
//            );

//            return result.ProgramAddress;
//        }
//    }
//}
