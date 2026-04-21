using Solnet.Wallet;
using System.Text;
namespace MineSol.Backend.Services
{
    public static class PdaService
    {
        public static string FindUserDataPda(string userPublicKey, string programId)
        {
            var userPk = new PublicKey(userPublicKey);
            var programPk = new PublicKey(programId);

            bool success = PublicKey.TryFindProgramAddress(
                new List<byte[]>
                {
                Encoding.UTF8.GetBytes("user-entry"),
                userPk.KeyBytes
                },
                programPk,
                out PublicKey pda,
                out byte bump
            );

            if (!success)
                throw new InvalidOperationException("Could not derive PDA.");

            return pda.Key;
        }
    }
}

//public static (string Pda, byte Bump) FindUserDataPda(string userPublicKey, string programId)
//{
//    var userPk = new PublicKey(userPublicKey);
//    var programPk = new PublicKey(programId);

//    bool success = PublicKey.TryFindProgramAddress(
//        new List<byte[]>
//        {
//            Encoding.UTF8.GetBytes("user-entry"),
//            userPk.KeyBytes
//        },
//        programPk,
//        out PublicKey pda,
//        out byte bump
//    );

//    if (!success)
//        throw new InvalidOperationException("Could not derive PDA.");

//    return (pda.Key, bump);
//}
