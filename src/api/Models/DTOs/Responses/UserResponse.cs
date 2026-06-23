namespace api.Models.DTOs.Responses;

public class UserResponse
{
    /// <summary>
    /// ユーザーID
    /// </summary>
    public int UserId { get; set; }
    /// <summary>
    /// 名
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    /// <summary>
    /// 姓
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    /// <summary>
    /// メールアドレス
    /// </summary>
    public string Email { get; set; } = string.Empty;
}