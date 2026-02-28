using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.CommentDtos
{
    public class CommentRequest
    {
        [MaxLength(300)]
        public string comment { get; set; } = string.Empty;
        public Guid PostId { get; set; } 
        public Guid UserId { get; set; }
    }
}
