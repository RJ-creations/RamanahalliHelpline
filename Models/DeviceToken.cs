using System;

namespace Ramanahalli.Models
{
    public class DeviceToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = null!;
        public string? Name { get; set; }
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }
}
