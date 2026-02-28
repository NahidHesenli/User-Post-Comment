using Api.Dtos.CommentDtos;
using Api.Dtos.UserDtos;
using Api.Models;

namespace Api.Dtos.PostDtos
{
    public class PostResponse
    {
        public string PostTitle { get; set; } = string.Empty;
        public string PostText { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string? CategoryName { get; set; }
        public List<CommentResponse>? Comments { get; set; }
    }
}
