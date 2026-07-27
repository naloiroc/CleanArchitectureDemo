using FluentValidation;
using Application.DTOs.User;

namespace Application.Validators.User;

public class GetUserListValidator : AbstractValidator<GetUserListDto>
{
    public GetUserListValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}