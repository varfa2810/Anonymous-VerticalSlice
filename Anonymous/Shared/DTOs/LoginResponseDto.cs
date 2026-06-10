using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
