namespace MineSol.Backend.Utils
{
    using Solnet.Wallet;
    using System.Buffers.Binary;
    using System.Text;

    public static class UserEntryAccountParser
    {
        public static UserEntryAccountDto Parse(byte[] data)
        {
            if (data == null || data.Length < 74)
                throw new InvalidOperationException("UserEntry account data is too short.");

            int offset = 0;

            // Skip 8-byte Anchor discriminator
            offset += 8;

            byte[] userBytes = data[offset..(offset + 32)];
            offset += 32;

            ulong roundId = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(offset, 8));
            offset += 8;

            ulong startRange = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(offset, 8));
            offset += 8;

            ulong endRange = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(offset, 8));
            offset += 8;

            ulong incrementsBought = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(offset, 8));
            offset += 8;

            bool claimed = data[offset] != 0;
            offset += 1;

            byte bump = data[offset];

            return new UserEntryAccountDto
            {
                User = new PublicKey(userBytes).Key,
                RoundId = roundId,
                StartRange = startRange,
                EndRange = endRange,
                IncrementsBought = incrementsBought,
                Claimed = claimed,
                Bump = bump
            };
        }
        public static string DeriveUserEntryPda(string userPublicKey, string programId)
        {
            var seeds = new byte[][]
            {
        Encoding.UTF8.GetBytes("user-entry"),
        new PublicKey(userPublicKey).KeyBytes
            };

            bool found = PublicKey.TryFindProgramAddress(
                seeds,
                new PublicKey(programId),
                out PublicKey pda,
                out byte bump);

            if (!found)
                throw new InvalidOperationException("Could not derive PDA.");

            return pda.Key;
        }
    }
}
