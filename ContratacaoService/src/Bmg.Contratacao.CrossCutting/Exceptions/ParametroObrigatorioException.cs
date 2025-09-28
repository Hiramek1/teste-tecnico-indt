using System.Collections.ObjectModel;

namespace Bmg.Contratacao.CrossCutting.Exceptions;

public class ParametroObrigatorioException : CustomException
{
    public ParametroObrigatorioException(string message) : base(message)
    {
    }

    public ParametroObrigatorioException(string message, Collection<CustomException> innerExceptions) : base(message, innerExceptions)
    {
    }

    public ParametroObrigatorioException(string message, Exception innerException) : base(message, innerException)
    {
    }
}