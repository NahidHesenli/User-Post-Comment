using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.CommentDtos
{
    public class CommentResponse
    {
        public string comment { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; } = DateTime.UtcNow;
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
    }
}
