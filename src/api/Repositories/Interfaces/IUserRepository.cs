using api.Models.Entities;

namespace api.Repositories.Interfaces;

public interface IUserRepository
{
    /// <summary>
    /// ユーザーを追加する
    /// </summary>
    /// <param name="user">追加するユーザーの情報</param>
    /// <returns>追加されたユーザーの情報</returns>
    User Add(User user);
    /// <summary>
    /// すべてのユーザーを取得する
    /// </summary>
    /// <returns>すべてのユーザーの情報</returns>
    IReadOnlyList<User> GetAll();
    /// <summary>
    /// 指定したメールアドレスのユーザーを取得する
    /// </summary>
    /// <param name="email">ユーザーのメールアドレス</param>
    /// <returns>指定したメールアドレスのユーザーの情報</returns>
    User? GetByEmail(string email);
}
