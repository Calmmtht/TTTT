using Microsoft.EntityFrameworkCore;

namespace Bot.Models
{
    [PrimaryKey(nameof(UserId), nameof(BotTradingId))]
    public class UserBot
    {
        public string? UserId { get; set; }
        public User? User { get; set; }
        public int BotTradingId { get; set; }
        public BotTrading? BotTradings { get; set; }
        // Store multiple Discord webhook links for this user's bot.
        // We'll persist this as JSON in the database via a ValueConverter in DbContext.
        public List<string>? LinkDC { get; set; } = new List<string>();

    }
}
