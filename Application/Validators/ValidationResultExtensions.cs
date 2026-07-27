using FluentValidation;
using FluentValidation.Results;

namespace Application.Validators;

/*
internal static class ValidationResultExtensions
{
    public static ValidationException ToDomainException(this ValidationResult result) =>
        new(result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
}

*/