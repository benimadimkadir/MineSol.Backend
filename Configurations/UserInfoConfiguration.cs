using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MineSol.Backend.Configurations
{

        public class UserInfoConfiguration : IEntityTypeConfiguration<UserInfo>
    {
        public void Configure(EntityTypeBuilder<UserInfo> builder)
        {
            builder.ToTable("UserInfos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PublicKey)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.TotalFreeMined)
                .IsRequired();

            builder.Property(x => x.Swings)
                .IsRequired();

            builder.Property(x => x.Expedition)
                .IsRequired();

            builder.Property(x => x.ToolUpgradeAmount)
                .IsRequired();

            builder.Property(x => x.LastSwingTime)
                .IsRequired(false);

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasIndex(x => x.PublicKey)
                .IsUnique();
        }
    }
}
    

