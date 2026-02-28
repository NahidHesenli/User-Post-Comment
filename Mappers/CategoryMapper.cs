using Api.Dtos.CategoryDtos;
using Api.Models;

namespace Api.Mappers
{
    public static class CategoryMapper
    {
        public static Category toCategoryRequest(this CategoryRequest category)
        {
            return new Category
            {
                Name = category.Name
            };
        }
        public static CategoryResponse toCategoryResponse(this Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Posts = category.Posts.Select(x => x.toPostResponse()).ToList()
            };
        }
        public static void toCategoryUpdate(this Category category,CategoryUpdate cata)
        {
            category.Name = cata.Name;
        }
    }
}
