using FluentValidation;
using Application.DTOs.User;
namespace Application.Validators.User;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("姓名為必填")
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email 為必填")
            .EmailAddress().WithMessage("Email 格式錯誤");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("電話為必填")
            .Matches(@"^09\d{8}$").WithMessage("手機格式錯誤");
    }
}