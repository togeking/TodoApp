using api.Models.DTOs.Requests;
using api.Models.DTOs.Responses;
using api.Models.Entities;
using api.Repositories.Interfaces;
using api.Services.Interfaces;
using api.Models.Mappings;

namespace api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc/>
    public UserResponse RegisterUser(RegisterUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email.Trim()) ||
            string.IsNullOrWhiteSpace(request.FirstName.Trim()) ||
            string.IsNullOrWhiteSpace(request.LastName.Trim()))
        {
            throw new ArgumentException("メールアドレス、名、姓は必須です。");
        }

        var user = _userRepository.Add(request.ToEntity());
        return user.ToResponse();
    }

    /// <inheritdoc/>
    public IReadOnlyList<UserResponse> GetAllUsers()
    {
        return _userRepository.GetAll().Select(u => u.ToResponse()).ToList();
    }

    /// <inheritdoc/>
    public UserResponse? GetUserByEmail(string email)
    {
        var user = _userRepository.GetByEmail(email);
        return user is null ? null : user.ToResponse();
    }
}
