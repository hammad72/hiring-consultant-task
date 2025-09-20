using Application.Common;
using Microsoft.AspNetCore.WebUtilities;
using System.Net;

namespace UserMgmt.Api.Middleware;

public class ExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
    {
        try
        {
            await next(ctx);
        }
        catch (NotFoundException ex)
        {
            await writeProblem(ctx, (int)HttpStatusCode.NotFound, ex.Message);
        }
        catch (ConflictException ex)
        {
            await writeProblem(ctx, (int)HttpStatusCode.Conflict, ex.Message);
        }
        catch (Exception ex)
        {
            await writeProblem(ctx, (int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            // Optionally log ex
        }
    }

    private static async Task writeProblem(HttpContext ctx, int status, string detail)
    {
        ctx.Response.ContentType = "application/problem+json";
        ctx.Response.StatusCode = status;
        var problem = Results.Problem(statusCode: status, detail: detail, title: ReasonPhrases.GetReasonPhrase(status));
        await problem.ExecuteAsync(ctx);
    }
}
