using Microsoft.AspNetCore.Mvc;
using Ramanahalli.Data;
using Ramanahalli.Models;

namespace Ramanahalli.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokensController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TokensController(AppDbContext db) { _db = db; }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token)) return BadRequest("token empty");
            var existing = _db.DeviceTokens.FirstOrDefault(t=>t.Token==dto.Token);
            if (existing == null)
            {
                _db.DeviceTokens.Add(new DeviceToken { Token = dto.Token, Name = dto.Name });
                _db.SaveChanges();
            }
            return Ok(new { message = "registered" });
        }

        public class RegisterDto { public string Token { get; set; } = null!; public string? Name { get; set; } }
    }
}
