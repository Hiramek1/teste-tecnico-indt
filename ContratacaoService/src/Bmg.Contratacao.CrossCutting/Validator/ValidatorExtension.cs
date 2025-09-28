using FluentValidation;

namespace Bmg.Contratacao.CrossCutting.Validator;

public static class ValidatorExtension
{
    public static IRuleBuilderOptions<T, string> NotNullOrEmpty<T>(this IRuleBuilder<T, string> ruleBuilder, string errorMessage)
    {
        return ruleBuilder
            .NotNull().WithMessage(errorMessage)
            .NotEmpty().WithMessage(errorMessage);
    }
}