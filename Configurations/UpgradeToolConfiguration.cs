using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class UpgradeToolConfiguration : IEntityTypeConfiguration<UpgradeTool>
    {
        public void Configure(EntityTypeBuilder<UpgradeTool> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UpgradeDate)
                .IsRequired();

            builder.Property(x => x.UpgradeAmount)
                .IsRequired();

            builder.Property(x => x.TransactionSignature)
                .HasMaxLength(150);

            builder.Property(x => x.IsConfirmed)
                .IsRequired();

            builder.Property(x => x.IsFailed)
                .IsRequired();

            builder.Property(x => x.FailureReason)
                .HasMaxLength(300);

            builder.HasOne(x => x.UserInfo)
                .WithMany(x => x.UpgradeTools)
                .HasForeignKey(x => x.UserInfoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.UserExpedition)
                .WithOne(x => x.UpgradeTool)
                .HasForeignKey<UpgradeTool>(x => x.UserExpeditionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.TransactionSignature)
                .IsUnique();

            builder.HasIndex(x => x.UserExpeditionId)
                .IsUnique();
        }
    }
}