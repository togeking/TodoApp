namespace api.Models.DTOs.Requests;

/// <summary>ユーザー登録リクエスト</summary>
/// <param name="Email">ユーザーのメールアドレス</param>
/// <param name="FirstName">ユーザーの名</param>
/// <param name="LastName">ユーザーの姓</param>
public class RegisterUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}