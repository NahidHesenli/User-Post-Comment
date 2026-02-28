using Api.Dtos.PostDtos;
using Api.Models;

namespace Api.Mappers
{
    public static class PostMapper
    {
        public static Post toPostRequest(this PostRequest post)
        {
            return new Post
            {
                PostTitle=post.PostTitle,
                PostText=post.PostText,
                UserId=post.UserId,
                CategoryName=post.CategoryName,
            };
        }
        public static PostResponse toPostResponse(this Post post)
        {
            return new PostResponse
            {
                PostTitle = post.PostTitle,
                PostText =post.PostText,
                UserId=post.UserId,
                CategoryName=post.CategoryName,
                Comments=post.Comments.Select(x=>x.toCommentResponse()).ToList(),
            };
        }
        public static void toPostUpdate(this Post post, PostUpdate updatedpost)
        {
            post.PostTitle= updatedpost.PostTitle;
            post.PostText= updatedpost.PostText;
            post.CategoryName= updatedpost.CategoryName;
        }
    }
}
