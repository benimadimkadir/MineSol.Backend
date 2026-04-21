using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class UserExpeditionConfuguration : IEntityTypeConfiguration<UserExpedition>
    {
        public void Configure(EntityTypeBuilder<UserExpedition> builder)
        {
            builder.ToTable("UserExpeditions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PublicKey)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.SwingCount)
                .IsRequired();

            builder.Property(x => x.SharedRewardLamports)
                .IsRequired();

            builder.Property(x => x.IsWinner)
                .IsRequired();

            builder.Property(x => x.ToolUpgradeAmount)
                .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();

            builder.HasOne(x => x.UserInfo)
                .WithMany()
                .HasForeignKey(x => x.UserInfoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Expedition)
                .WithMany(x => x.UserExpeditions)
                .HasForeignKey(x => x.ExpeditionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.UserInfoId, x.ExpeditionId })
                .IsUnique();

            builder.HasIndex(x => x.PublicKey);
            builder.HasOne(x => x.UserInfo)
            .WithMany(x => x.UserExpeditions)
            .HasForeignKey(x => x.UserInfoId)
            .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
