using Microsoft.AspNetCore.Mvc;
using Bot.DbContext;
using Bot.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Bot.Controllers
{
    [Route("api/userbot/{botId}/links")]
    [ApiController]
    [Authorize]
    public class UserBotWebhookController : ControllerBase
    {
        private readonly MyDbContext _dbContext;

        public UserBotWebhookController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetLinks([FromRoute] string botId)
        {
            Console.WriteLine($"[UserBotWebhookController] GET /api/userbot/{botId}/links - Origin: {Request.Headers["Origin"]}");
            if (!int.TryParse(botId, out var parsedBotId))
            {
                Console.WriteLine($"[UserBotWebhookController] Invalid botId: {botId}");
                return BadRequest(new { message = "Invalid botId", botId });
            }

            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                Console.WriteLine("[UserBotWebhookController] Unauthorized: No user ID found");
                return Unauthorized(new { message = "User not authenticated" });
            }

            Console.WriteLine($"[UserBotWebhookController] Fetching UserBot for UserId: {userId}, BotTradingId: {parsedBotId}");
            var userBot = await _dbContext.UserBots
                .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BotTradingId == parsedBotId);

            if (userBot == null)
            {
                Console.WriteLine($"[UserBotWebhookController] No UserBot found for UserId: {userId}, BotTradingId: {parsedBotId}");
                return Ok(new List<string>());
            }

            var webhooks = userBot.LinkDC ?? new List<string>();
            Console.WriteLine($"[UserBotWebhookController] Found UserBot with LinkDC: {webhooks.Count} webhooks, Content: {string.Join(", ", webhooks)}");
            return Ok(webhooks);
        }

        public class AddLinkRequest
        {
            public string? WebhookUrl { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> AddLink([FromRoute] string botId, [FromBody] AddLinkRequest request)
        {
            Console.WriteLine($"[UserBotWebhookController] POST /api/userbot/{botId}/links - WebhookUrl: {request?.WebhookUrl}, Origin: {Request.Headers["Origin"]}");
            if (!int.TryParse(botId, out var parsedBotId))
            {
                Console.WriteLine($"[UserBotWebhookController] Invalid botId: {botId}");
                return BadRequest(new { message = "Invalid botId", botId });
            }

            var webhookUrl = request?.WebhookUrl;
            if (string.IsNullOrWhiteSpace(webhookUrl))
            {
                Console.WriteLine("[UserBotWebhookController] Invalid webhookUrl");
                return BadRequest(new { message = "Invalid webhookUrl" });
            }

            if (!webhookUrl.StartsWith("https://discord.com/api/webhooks/") &&
                !webhookUrl.StartsWith("https://discordapp.com/api/webhooks/"))
            {
                Console.WriteLine($"[UserBotWebhookController] Invalid Discord webhook URL: {webhookUrl}");
                return BadRequest(new { message = "Invalid Discord webhook URL", webhookUrl });
            }

            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                Console.WriteLine("[UserBotWebhookController] Unauthorized: No user ID found");
                return Unauthorized(new { message = "User not authenticated" });
            }

            var userBot = await _dbContext.UserBots
                .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BotTradingId == parsedBotId);

            if (userBot == null)
            {
                Console.WriteLine($"[UserBotWebhookController] Creating new UserBot for UserId: {userId}, BotTradingId: {parsedBotId}");
                userBot = new UserBot
                {
                    UserId = userId,
                    BotTradingId = parsedBotId,
                    LinkDC = new List<string>()
                };
                _dbContext.UserBots.Add(userBot);
            }

            userBot.LinkDC ??= new List<string>();

            if (userBot.LinkDC.Any(url => url.Equals(webhookUrl, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"[UserBotWebhookController] Webhook URL already exists: {webhookUrl}");
                return BadRequest(new { message = "Webhook URL already exists", webhookUrl });
            }

            // Modify the list and reassign to ensure EF Core change-tracking detects the change
            userBot.LinkDC.Add(webhookUrl);
            userBot.LinkDC = userBot.LinkDC.ToList();
            try
            {
                await _dbContext.SaveChangesAsync();
                Console.WriteLine($"[UserBotWebhookController] Webhook added successfully for UserId: {userId}, BotTradingId: {parsedBotId}. Total webhooks: {userBot.LinkDC.Count}, Content: {string.Join(", ", userBot.LinkDC)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UserBotWebhookController] Error saving webhook: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Error saving webhook to database", error = ex.Message });
            }

            return Ok(userBot.LinkDC);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteLink([FromRoute] string botId, [FromQuery] string? webhookUrl)
        {
            Console.WriteLine($"[UserBotWebhookController] DELETE /api/userbot/{botId}/links - WebhookUrl: {webhookUrl}, Origin: {Request.Headers["Origin"]}");
            if (!int.TryParse(botId, out var parsedBotId))
            {
                Console.WriteLine($"[UserBotWebhookController] Invalid botId: {botId}");
                return BadRequest(new { message = "Invalid botId", botId });
            }

            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                Console.WriteLine("[UserBotWebhookController] Unauthorized: No user ID found");
                return Unauthorized(new { message = "User not authenticated" });
            }

            if (string.IsNullOrWhiteSpace(webhookUrl))
            {
                Console.WriteLine("[UserBotWebhookController] webhookUrl is required");
                return BadRequest(new { message = "webhookUrl is required in query" });
            }

            var userBot = await _dbContext.UserBots
                .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BotTradingId == parsedBotId);

            if (userBot == null || userBot.LinkDC == null)
            {
                Console.WriteLine($"[UserBotWebhookController] No UserBot or webhooks found for UserId: {userId}, BotTradingId: {parsedBotId}");
                return Ok(new List<string>());
            }

            var removed = userBot.LinkDC.RemoveAll(l => l.Equals(webhookUrl, StringComparison.OrdinalIgnoreCase)) > 0;
            if (removed)
            {
                // reassign to a new list instance so EF Core knows the property value changed
                userBot.LinkDC = userBot.LinkDC.ToList();
            }
            if (!removed)
            {
                Console.WriteLine($"[UserBotWebhookController] Webhook URL not found: {webhookUrl}");
                return Ok(userBot.LinkDC);
            }

            try
            {
                await _dbContext.SaveChangesAsync();
                Console.WriteLine($"[UserBotWebhookController] Webhook deleted successfully for UserId: {userId}, BotTradingId: {parsedBotId}. Remaining webhooks: {userBot.LinkDC.Count}, Content: {string.Join(", ", userBot.LinkDC)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UserBotWebhookController] Error deleting webhook: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Error deleting webhook from database", error = ex.Message });
            }

            return Ok(userBot.LinkDC);
        }
    }
}