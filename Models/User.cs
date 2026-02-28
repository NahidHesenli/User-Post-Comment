using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class User
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public string Name { get; set; }=string.Empty;
        [Required,EmailAddress]
        public string Email { get; set; }= string.Empty;
        [Required,MaxLength(50),MinLength(6)]
        public string Password { get; set; }= string.Empty;
        public DateTime CreationTime { get; set; } = DateTime.UtcNow;
        public List<Post> Posts { get; set; } = new List<Post>();
        public List<Comment> UserComments { get; set;} = new List<Comment>();
    }
}
