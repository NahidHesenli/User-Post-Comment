using Api.Models;

namespace Api.Dtos.PostDtos
{
    public class PostRequest
    {
        public string PostTitle { get; set; } = string.Empty;
        public string PostText { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string? CategoryName { get; set; }
    }
}
