using Bot.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
namespace Bot.DbContext
{
    public class MyDbContext : IdentityDbContext<User>
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public virtual DbSet<BotSignal> BotSignals { get; set; }
        public DbSet<BotTrading> BotsTrading { get; set; }
        public DbSet<UserBot> UserBots { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<LogHistory> LogHistorys { get; set; }
        public DbSet<PriceBot> PriceBots { get; set; }
        public DbSet<ProfitLoss> ProfitLosses { get; set; }
        public DbSet<PurchaseHistory> PurchaseHistories { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Contents> Contents { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
{
        builder.Entity<BotSignal>()
            .HasOne(s => s.BotTrading)
            .WithMany(t => t.BotSignals)
            .HasForeignKey(s => s.BotTradingId)
            .OnDelete(DeleteBehavior.Cascade); // hoặc Restrict nếu muốn

        base.OnModelCreating(builder);
    
    // Persist UserBot.LinkDC as JSON string
            builder.Entity<UserBot>(eb =>
            {
                eb.Property(ub => ub.LinkDC)
                    .HasConversion(
                        v => JsonSerializer.Serialize<List<string>>(v ?? new List<string>(), new JsonSerializerOptions()),
                        v => JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions()) ?? new List<string>())
                    .HasColumnType("text");
            });
}
    }
}
