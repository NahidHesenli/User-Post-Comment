using Api.Dtos.PostDtos;
using Api.Models;

namespace Api.Dtos.CategoryDtos
{
    public class CategoryResponse
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public List<PostResponse> Posts { get; set; } = new List<PostResponse>();
    }
}
