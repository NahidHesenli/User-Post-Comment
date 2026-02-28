using Api.Dtos.CommentDtos;
using Api.Models;

namespace Api.Mappers
{
    public static class CommentMapper
    {
        public static Comment toCommentRequest(this CommentRequest request)
        {
            return new Comment
            {
                comment=request.comment,
                PostId = request.PostId,
                UserId = request.UserId,
            };
        }
        public static CommentResponse toCommentResponse(this Comment response)
        {
            return new CommentResponse
            {
                comment = response.comment,
                CreationTime=response.CreationTime,
                PostId=response.PostId,
                UserId=response.UserId,
            };
        }
        public static void toCommentUpdate(this Comment update,CommentUpdate updated)
        {
            update.comment = updated.comment;
        }
    }
}
