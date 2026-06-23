namespace api.Models.Entities;

/// <summary>
/// T_Userテーブルに対応するentityクラス
/// </summary>
public class User
{
    /// <summary>ユーザID</summary>
    public int UserId { get; set; }

    /// <summary>メールアドレス</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>名</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>姓</summary>
    public string LastName { get; set; } = string.Empty;
}