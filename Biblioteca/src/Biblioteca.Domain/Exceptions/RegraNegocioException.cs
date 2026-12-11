namespace Biblioteca.Domain.Exceptions;

/// <summary>
/// Lançada pela camada de serviço quando uma regra de negócio é violada.
/// Na API é convertida em 400 Bad Request; no MVC vira mensagem de erro na tela.
/// </summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem)
    {
    }
}
