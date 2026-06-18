/// <summary>
/// T_Userテーブルに対応するentityクラス
/// </summary>
public static class User
{
    /// <summary>ユーザID</summary>
    public static int Id { get; set; }
    /// <summary>メールアドレス</summary>
    public static string Email { get; set; } = string.Empty;
    /// <summary>名</summary>
    public static string FirstName { get; set; } = string.Empty;
    /// <summary>姓</summary>
    public static string LastName { get; set; } = string.Empty;
}