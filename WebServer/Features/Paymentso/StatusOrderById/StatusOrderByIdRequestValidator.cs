using FastEndpoints;
using FluentValidation;

namespace WebServer.Features.Paymentso.StatusOrderById
{
    public class StatusOrderByIdRequestValidator : Validator<StatusOrderByIdRequest>
    {
        public StatusOrderByIdRequestValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Continue;

            RuleFor(request => request.OrderId)
                .NotNull()
                .NotEmpty();
        }
    }
}
