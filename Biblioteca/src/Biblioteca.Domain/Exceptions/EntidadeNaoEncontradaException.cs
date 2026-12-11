namespace Biblioteca.Domain.Exceptions;

/// <summary>
/// Lançada quando um registro buscado por Id não existe.
/// Na API é convertida em 404 Not Found.
/// </summary>
public class EntidadeNaoEncontradaException : Exception
{
    public EntidadeNaoEncontradaException(string mensagem) : base(mensagem)
    {
    }
}
