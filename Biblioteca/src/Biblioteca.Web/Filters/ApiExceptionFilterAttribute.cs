using Biblioteca.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Biblioteca.Web.Filters;

/// <summary>
/// Converte as exceções lançadas pela camada de serviço em respostas HTTP semânticas:
///  - EntidadeNaoEncontradaException -> 404 Not Found
///  - RegraNegocioException          -> 400 Bad Request
/// </summary>
public sealed class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        switch (context.Exception)
        {
            case EntidadeNaoEncontradaException ex:
                context.Result = new NotFoundObjectResult(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Recurso não encontrado.",
                    Detail = ex.Message
                });
                context.ExceptionHandled = true;
                break;

            case RegraNegocioException ex:
                context.Result = new BadRequestObjectResult(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Regra de negócio violada.",
                    Detail = ex.Message
                });
                context.ExceptionHandled = true;
                break;
        }
    }
}
