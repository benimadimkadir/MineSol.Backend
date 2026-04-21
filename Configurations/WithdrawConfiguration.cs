using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class WithdrawConfiguration : IEntityTypeConfiguration<Withdraw>
    {
        public void Configure(EntityTypeBuilder<Withdraw> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ClaimId)
                .IsRequired();

            builder.Property(x => x.TransactionSignature)
                .HasMaxLength(150);

            builder.Property(x => x.WithdrawDate)
                .IsRequired();

            builder.Property(x => x.WithdrawAmount)
                .IsRequired();

            builder.Property(x => x.IsConfirmed)
                .IsRequired();

            builder.HasOne(x => x.UserInfo)
                .WithMany(x => x.Withdraws)
                .HasForeignKey(x => x.UserInfoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.TransactionSignature)
                .IsUnique();

            builder.HasIndex(x => new { x.UserInfoId, x.ClaimId })
                .IsUnique();
        }
    }
}