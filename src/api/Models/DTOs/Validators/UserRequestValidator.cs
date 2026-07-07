using FluentValidation;
using api.Models.DTOs.Requests;

namespace api.Models.DTOs.Validators;

public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        // 必須チェック ＆ メアド形式チェック
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("メールアドレスは必須です。")
            .EmailAddress().WithMessage("メールアドレスの形式が正しくありません。");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("名は必須です。");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("姓は必須です。");
    }
}