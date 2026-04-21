using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class ReferralBalanceConfiguration : IEntityTypeConfiguration<ReferralBalance>
    {
        public void Configure(EntityTypeBuilder<ReferralBalance> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PendingAmount)
                .HasPrecision(18, 8);

            builder.Property(x => x.ConfirmedAmount)
                .HasPrecision(18, 8);

            builder.Property(x => x.PaidAmount)
                .HasPrecision(18, 8);

            builder.HasOne(x => x.User)
                .WithOne(x => x.ReferralBalance)
                .HasForeignKey<ReferralBalance>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.UserId)
                .IsUnique();

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}
