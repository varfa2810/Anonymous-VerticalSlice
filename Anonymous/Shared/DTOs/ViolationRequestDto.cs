using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.DTOs
{
    public class ViolationRequestDto
    {

        [Required]
        public int MessageId { get; set; }

        [Required]
        public int ViolatedOption { get; set; }
        public string? Comment { get; set; }

    }

}
