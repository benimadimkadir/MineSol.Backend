using Microsoft.EntityFrameworkCore;
using MineSol.Backend.Configurations;
using MineSol.Backend.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MineSol.Backend.Context
{
    public class MineSolContext : DbContext
    {
        public MineSolContext(DbContextOptions<MineSolContext> options) : base(options)
        {
        }
        public DbSet<UserInfo>? Users { get; set; }
        public DbSet<AppUser>? AppUsers { get; set; }
        public DbSet<Expedition> Expeditions { get; set; }
        public DbSet<GameState> GameStates { get; set; }
        public DbSet<ReferralBalance> ReferralBalances { get; set; }
        public DbSet<ReferralRewardEvent> ReferralRewardEvents { get; set; }
        public DbSet<UserExpedition> UserExpeditions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserInfoConfiguration());
            modelBuilder.ApplyConfiguration(new AppUserConfiguration());
            modelBuilder.ApplyConfiguration(new ExpeditionConfiguration());
            modelBuilder.ApplyConfiguration(new GameStateConfiguration());
            modelBuilder.ApplyConfiguration(new ReferralBalanceConfiguration());
            modelBuilder.ApplyConfiguration(new ReferralRewardEventConfiguration());
            modelBuilder.ApplyConfiguration(new UserExpeditionConfuguration());
            modelBuilder.ApplyConfiguration(new WithdrawConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
