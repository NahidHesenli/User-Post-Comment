namespace Api.Dtos.PostDtos
{
    public class PostUpdate
    {
        public string PostTitle { get; set; } = string.Empty;
        public string PostText { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
    }
}
