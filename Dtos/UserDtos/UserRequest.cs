using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.UserDtos
{
    public class UserRequest
    {
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MaxLength(50), MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
