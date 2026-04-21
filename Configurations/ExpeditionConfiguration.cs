using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class ExpeditionConfiguration : IEntityTypeConfiguration<Expedition>
    {
        public void Configure(EntityTypeBuilder<Expedition> builder)
        {
            builder.ToTable("Expeditions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ExpeditionNumber)
                .IsRequired();

            builder.Property(x => x.TotalTreasureLamports)
                .IsRequired();

            builder.Property(x => x.WinnerPrizeLamports)
                .IsRequired();

            builder.Property(x => x.SharedRewardPoolLamports)
                .IsRequired();

            builder.Property(x => x.TotalSwings)
                .IsRequired();

            builder.Property(x => x.RandomnessRevealed)
                .IsRequired();

            builder.Property(x => x.RewardsDistributed)
                .IsRequired();

            builder.Property(x => x.StartedAtUtc)
                .IsRequired();

            builder.Property(x => x.EndedAtUtc)
                .IsRequired(false);

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasMany(x => x.UserExpeditions)
                .WithOne(x => x.Expedition)
                .HasForeignKey(x => x.ExpeditionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.ExpeditionNumber)
                .IsUnique();
        }
        }
}
