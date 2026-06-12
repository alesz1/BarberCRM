using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models;
using WebPush;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BarberCRM.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PushController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PushController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("subscribe")]
        [EnableRateLimiting("PushPolicy")]
        public async Task<IActionResult> Subscribe([FromBody] PushSubscriptionViewModel sub)
        {
            if (string.IsNullOrWhiteSpace(sub.Endpoint) || sub.Keys == null
                || string.IsNullOrWhiteSpace(sub.Keys.P256dh) || string.IsNullOrWhiteSpace(sub.Keys.Auth))
            {
                return BadRequest(new { success = false, message = "Dados de inscrição inválidos." });
            }

            var existing = await _context.PushSubscriptions
                .FirstOrDefaultAsync(s => s.Endpoint == sub.Endpoint);

            if (existing == null)
            {
                var newSub = new Models.PushSubscription
                {
                    Endpoint = sub.Endpoint,
                    P256dh = sub.Keys.P256dh,
                    Auth = sub.Keys.Auth
                };

                _context.PushSubscriptions.Add(newSub);
                await _context.SaveChangesAsync();
            }

            return Ok(new { success = true });
        }

        [HttpPost("send-test")]
        public async Task<IActionResult> SendTest()
        {
            // Fake VAPID details for demo purposes. 
            // In a real SaaS, generate these via WebPush library and store securely.
            var vapidDetails = new VapidDetails(
                "mailto:admin@barbercrm.com",
                "BLpP_YQhU8j-G-b4Z5O3Qy-78A7Zc1hIeI8D0r4mE7C9s9G_K9M_e8a2E-q3Y2O9_eA_s9Q8W_p1E9C_M8H_q8I", 
                "g_Q8M-s9Z_m-C9r_e9D-o_q8T_u9D_W8Y_a9B_s9A_c"
            );

            var subscriptions = await _context.PushSubscriptions.ToListAsync();
            var webPushClient = new WebPushClient();

            int sent = 0;
            foreach (var sub in subscriptions)
            {
                try
                {
                    var pushSubscription = new WebPush.PushSubscription(sub.Endpoint, sub.P256dh, sub.Auth);
                    var payload = JsonSerializer.Serialize(new { title = "BarberCRM Pro", message = "Notificação PWA funcionando!" });
                    await webPushClient.SendNotificationAsync(pushSubscription, payload, vapidDetails);
                    sent++;
                }
                catch (Exception)
                {
                    // Ignore failures (e.g. invalid endpoint)
                }
            }

            return Ok(new { success = true, sent = sent });
        }
    }

    public class PushSubscriptionViewModel
    {
        public string Endpoint { get; set; } = string.Empty;
        public PushKeysViewModel Keys { get; set; } = new();
    }

    public class PushKeysViewModel
    {
        [JsonPropertyName("p256dh")]
        public string P256dh { get; set; } = string.Empty;

        [JsonPropertyName("auth")]
        public string Auth { get; set; } = string.Empty;
    }
}
