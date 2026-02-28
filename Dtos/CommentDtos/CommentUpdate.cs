using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.CommentDtos
{
    public class CommentUpdate
    {
        [MaxLength(300)]
        public string comment { get; set; } = string.Empty;
    }
}
