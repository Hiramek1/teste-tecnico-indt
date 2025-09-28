using System.Collections.ObjectModel;

namespace Bmg.Contratacao.CrossCutting.Exceptions;

public abstract class CustomException : Exception
{
    public Collection<CustomException> InnerExceptions { get; }

    protected CustomException(string message) : base(message)
    {
        InnerExceptions = new Collection<CustomException>();
    }

    protected CustomException(string message, Collection<CustomException> innerExceptions) : base(message)
    {
        InnerExceptions = innerExceptions ?? new Collection<CustomException>();
    }

    protected CustomException(string message, Exception innerException) : base(message, innerException)
    {
        InnerExceptions = new Collection<CustomException>();
    }
}