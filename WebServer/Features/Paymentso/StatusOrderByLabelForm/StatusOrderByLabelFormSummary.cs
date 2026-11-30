using FastEndpoints;

namespace WebServer.Features.Paymentso.StatusOrderByLabelForm
{
    public class StatusOrderByLabelFormSummary : Summary<StatusOrderByLabelFormEndpoint, StatusOrderByLabelFormRequest>
    {
        public StatusOrderByLabelFormSummary()
        {
            Response<List<StatusOrderByLabelFormResponse>>(StatusCodes.Status200OK, contentType: "application/json");
            Response<Infrastructures.ResponseError.ProblemDetails>(StatusCodes.Status400BadRequest, contentType: "application/problem+json");
            Response<Infrastructures.ResponseError.ProblemDetails>(StatusCodes.Status401Unauthorized, contentType: "application/problem+json");
            Response<Infrastructures.ResponseError.ProblemDetails>(StatusCodes.Status404NotFound, contentType: "application/problem+json");
            Response<Infrastructures.ResponseError.ProblemDetails>(StatusCodes.Status500InternalServerError, contentType: "application/problem+json");
        }
    }
}
