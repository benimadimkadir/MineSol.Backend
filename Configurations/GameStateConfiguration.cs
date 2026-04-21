using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Configurations
{
    public class GameStateConfiguration : IEntityTypeConfiguration<GameState>
    {
        public void Configure(EntityTypeBuilder<GameState> builder)
        {
            builder.ToTable("GameStates");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CurrentExpeditionId)
                .IsRequired();
        }
    }
}
