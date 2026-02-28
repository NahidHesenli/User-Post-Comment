
using Api.Dtos.UserDtos;
using Api.Models;

namespace Api.Mappers
{
    public static class UserMapper
    {
        public static User toUserRequest(this UserRequest user)
        {
            return new User
            {
                Name= user.Name,
                Email = user.Email,
                Password= user.Password,
            };
        }
        public static UserResponse toUserResponse(this User user)
        {
            return new UserResponse
            {
                Name = user.Name,
                Email = user.Email,
                CreationTime = user.CreationTime,
                Posts = user.Posts.Select(x => x.toPostResponse()).ToList(),
                UserComments=user.UserComments.Select(x=>x.toCommentResponse()).ToList()
            };
        }
        public static void toUserUpdate(this User user,UserUpdate updateduser)
        {
            user.Name= updateduser.Name;
            user.Email= updateduser.Email;
            user.Password= updateduser.Password;
        }
    }
}
