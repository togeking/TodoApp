using api.Models.DTOs.Requests;
using api.Models.DTOs.Responses;

namespace api.Services.Interfaces;

public interface IUserService
{
    /// <summary>
    /// ユーザーを登録する
    /// </summary>
    /// <param name="request">登録するユーザーの情報</param>
    /// <returns>登録されたユーザーの情報</returns>
    UserResponse RegisterUser(RegisterUserRequest request);
    /// <summary>
    /// すべてのユーザーを取得する
    /// </summary>
    /// <returns>すべてのユーザーの情報</returns>
    IReadOnlyList<UserResponse> GetAllUsers();
    /// <summary>
    /// 指定したメールアドレスのユーザーを取得する
    /// </summary>
    /// <param name="email">ユーザーのメールアドレス</param>
    /// <returns>指定したメールアドレスのユーザーの情報</returns>
    UserResponse? GetUserByEmail(string email);
}
