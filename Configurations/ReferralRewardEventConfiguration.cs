using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class ReferralRewardEventConfiguration : IEntityTypeConfiguration<ReferralRewardEvent>
    {
        public void Configure(EntityTypeBuilder<ReferralRewardEvent> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SourceReference)
                .IsRequired()
                .HasMaxLength(150);

            //builder.Property(x => x.TriggerAmount)
            //    .HasPrecision(18, 8);

            //builder.Property(x => x.RewardAmount)
            //    .HasPrecision(18, 8);

            builder.HasOne(x => x.ReferrerUser)
                .WithMany(x => x.ReferralRewardEventsAsReferrer)
                .HasForeignKey(x => x.ReferrerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReferredUser)
                .WithMany(x => x.ReferralRewardEventsAsReferred)
                .HasForeignKey(x => x.ReferredUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.Source, x.SourceReference })
                .IsUnique();

        }
    }
}
