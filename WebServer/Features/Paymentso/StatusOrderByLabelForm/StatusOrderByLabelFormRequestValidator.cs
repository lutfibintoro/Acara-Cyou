using FastEndpoints;
using FluentValidation;

namespace WebServer.Features.Paymentso.StatusOrderByLabelForm
{
    public class StatusOrderByLabelFormRequestValidator : Validator<StatusOrderByLabelFormRequest>
    {
        public StatusOrderByLabelFormRequestValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Continue;

            RuleFor(request => request.FormCustomUrl)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .NotEmpty()
                .MinimumLength(1)
                .Matches(@"^[a-z0-9_-]+$").WithMessage("invalid format a-z 0-9 _ -");
        }
    }
}
