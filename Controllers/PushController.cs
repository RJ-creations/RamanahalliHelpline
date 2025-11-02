using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Messaging;
using Ramanahalli.Data;

namespace Ramanahalli.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PushController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PushController(AppDbContext db) { _db = db; }

        [HttpPost("sendAll")]
        public async Task<IActionResult> SendAll([FromBody] PushDto dto)
        {
            var tokens = _db.DeviceTokens.Select(t=>t.Token).ToArray();
            if (!tokens.Any()) return BadRequest("No device tokens registered.");

            var message = new MulticastMessage()
            {
                Tokens = tokens,
                Notification = new Notification { Title = dto.RaisedBy ?? "Alert", Body = dto.Message ?? "Help requested" },
                Data = new Dictionary<string,string> { { "lat", dto.Lat?.ToString() ?? "" }, { "lon", dto.Lon?.ToString() ?? "" }, { "raisedBy", dto.RaisedBy ?? "" } }
            };

            var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
            int successCount = response.Responses.Count(r => r.IsSuccess);
            int failureCount = response.Responses.Count(r => !r.IsSuccess);
            return Ok(new { successCount, failureCount });

        }

        public class PushDto { public string? RaisedBy { get; set; } public string? Message { get; set; } public double? Lat { get; set; } public double? Lon { get; set; } }
    }
}
