namespace Api.Models
{
    public class Post
    {
        public Guid Id { get; set; }= Guid.NewGuid();
        public string PostTitle { get; set; } = string.Empty;
        public string PostText { get; set; }=string.Empty;
        public List<Comment> Comments { get; set; }=new List<Comment>(); 
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public Category? Category { get; set; }
    }
}
