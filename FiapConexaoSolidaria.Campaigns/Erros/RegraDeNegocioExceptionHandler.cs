using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FiapConexaoSolidaria.Campaigns.Erros;

public sealed class RegraDeNegocioExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not RegraDeNegocioException regra)
        {
            return false;
        }

        httpContext.Response.StatusCode = regra.StatusCode;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = regra.StatusCode, Detail = regra.Message }
        });
    }
}
