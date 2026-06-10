using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Shared.DTOs
{
    public class ApiResponse<T>
    {
        public HttpStatusCode Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
