using api.Models.DTOs.Requests;
using api.Models.DTOs.Responses;
using api.Models.Entities;

namespace api.Models.Mappings
{
    public static class UserMapping
    {
        /// <summary>
        /// RegisterUserRequestをUserエンティティにマッピングする
        /// </summary>
        public static User ToEntity(this RegisterUserRequest request)
        {
            return new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email
            };
        }

        /// <summary>
        /// Maps User entity to UserResponse DTO
        /// </summary>
        public static UserResponse ToResponse(this User entity)
        {
            return new UserResponse
            {
                UserId = entity.UserId,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Email = entity.Email
            };
        }
    }
}

