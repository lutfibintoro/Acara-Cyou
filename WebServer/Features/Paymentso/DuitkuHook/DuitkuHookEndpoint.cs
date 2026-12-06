using System.Diagnostics;
using System.Text.Json;
using FastEndpoints;
using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.WebUtilities;

namespace WebServer.Features.Paymentso.DuitkuHook
{
    public class DuitkuHookEndpoint : Ep.Req<DuitkuHookRequest>.NoRes
    {
        private readonly ILogger<DuitkuHookEndpoint> _logger;
        private readonly ISender _sender;

        public DuitkuHookEndpoint(ILogger<DuitkuHookEndpoint> logger, ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        public override void Configure()
        {
            Post("/api/payment/duitku-hook");
            AllowAnonymous();
            AllowFormData(urlEncoded: true);
        }

        public override async Task HandleAsync(DuitkuHookRequest req, CancellationToken ct)
        {
            Result commandResult = await _sender.Send(new DuitkuHookCommand()
            {
                Amount = req.Body.Amount,
                CustomerName = req.Body.CustomerName,
                SettlementDate = req.Body.SettlementDate,
                IssuerCode = req.Body.IssuerCode,
                MerchantCode = req.Body.MerchantCode,
                MerchantOrderId = Guid.Parse(req.Body.MerchantOrderId),
                PublisherOrderId = req.Body.PublisherOrderId,
                MerchantUserId = req.Body.MerchantUserId,
                PaymentCode = req.Body.PaymentCode,
                ProductDetails = req.Body.ProductDetails,
                Reference = req.Body.Reference,
                SpUserHash = req.Body.SpUserHash,
                ResultCode = req.Body.ResultCode,
                Signature = req.Body.Signature
            }, ct);

            if (commandResult.IsFailed)
            {
                Infrastructures.ResponseError.ProblemDetails problemDetails = MapProblem(commandResult, HttpContext);
                await Send.StringAsync(JsonSerializer.Serialize(problemDetails), problemDetails.Status, "application/problem+json", cancellation: ct);
                return;
            }

            Ok result = TypedResults.Ok();
            await Send.ResultAsync(result);
        }

        #region failed mapping
        private static Infrastructures.ResponseError.ProblemDetails MapProblem(Result result, HttpContext httpContext)
        {
            IError[] errorResults = [.. result.Errors];

            var errors = new Infrastructures.ResponseError.Error[errorResults.Length];

            for (int i = 0; i < errorResults.Length; i++)
            {
                errors[i] = new Infrastructures.ResponseError.Error()
                {
                    Severity = ((Severity)errorResults[i].Metadata["severity"]).ToString(),
                    Reason = errorResults[i].Message,
                    Code = (string)errorResults[i].Metadata["code"],
                    Name = (string)errorResults[i].Metadata["fieldName"]

                };
            }

            return new Infrastructures.ResponseError.ProblemDetails()
            {
                Status = (int)errorResults[0].Metadata["status"],
                Title = ReasonPhrases.GetReasonPhrase((int)errorResults[0].Metadata["status"]),
                Detail = $"",
                Instance = $"{httpContext.Request.Path}",
                Type = new Uri($"https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/{(int)errorResults[0].Metadata["status"]}"),
                TraceId = $"{Activity.Current?.Id ?? httpContext.TraceIdentifier}",
                Errors = errors
            };
        }
        #endregion
    }
}