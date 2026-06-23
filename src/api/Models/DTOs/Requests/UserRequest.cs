namespace api.Models.DTOs.Requests;
public class RegisterUserRequest
{
    /// <summary>
    /// ユーザーのメールアドレス
    /// </summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>
    /// ユーザーの名
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    /// <summary>
    /// ユーザーの姓
    /// </summary>
    public string LastName { get; set; } = string.Empty;
}