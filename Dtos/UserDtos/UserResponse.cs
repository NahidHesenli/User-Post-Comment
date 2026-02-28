using Api.Dtos.CommentDtos;
using Api.Dtos.PostDtos;
using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.UserDtos
{
    public class UserResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; } = DateTime.UtcNow;
        public List<PostResponse>? Posts { get; set; }
        public List<CommentResponse> UserComments { get; set; }
    }
}
