using FastEndpoints;

namespace WebServer.Features.Paymentso.DuitkuHook
{
    public class DuitkuHookSummary : Summary<DuitkuHookEndpoint, DuitkuHookRequest>
    {
        public DuitkuHookSummary()
        {
            Response(StatusCodes.Status200OK);
            Response(StatusCodes.Status204NoContent);
            Response<Infrastructures.ResponseError.ProblemDetails>(StatusCodes.Status400BadRequest, contentType: "application/problem+json");
            Response<Infrastructures.ResponseError.ProblemDetails>(StatusCodes.Status500InternalServerError, contentType: "application/problem+json");
        }
    }
}
