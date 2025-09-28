using System.Collections.ObjectModel;
using Bmg.Contratacao.CrossCutting.Exceptions;
using FluentValidation;
using FluentValidation.Results;

namespace Bmg.Contratacao.CrossCutting.Validator;

public abstract class CustomValidatorBase<T> : AbstractValidator<T>
{
    protected override void RaiseValidationException(ValidationContext<T> context, ValidationResult result)
    {
        if (result!.Errors.Count == 1)
        {
            throw new ParametroObrigatorioException(result.Errors[0].ErrorMessage);
        }

        var innerExceptions = result.Errors
            .Skip(1)
            .Select(error => new ParametroObrigatorioException(error.ErrorMessage) as CustomException)
            .ToList();

        throw new ParametroObrigatorioException(result.Errors[0].ErrorMessage, new Collection<CustomException>(innerExceptions));
    }
}