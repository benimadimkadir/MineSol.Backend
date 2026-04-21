using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PublicKey)
                .IsRequired()
                .HasMaxLength(64);

            builder.HasIndex(x => x.PublicKey)
                .IsUnique();

            builder.HasOne(x => x.ReferredByUser)
                .WithMany(x => x.ReferredUsers)
                .HasForeignKey(x => x.ReferredByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
