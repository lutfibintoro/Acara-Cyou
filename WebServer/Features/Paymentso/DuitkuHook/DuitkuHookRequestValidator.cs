using System.Security.Cryptography;
using System.Text;
using FastEndpoints;
using FluentValidation;

namespace WebServer.Features.Paymentso.DuitkuHook
{
    public class DuitkuHookRequestValidator : Validator<DuitkuHookRequest>
    {
        public DuitkuHookRequestValidator(IConfiguration configuration)
        {
            RuleLevelCascadeMode = CascadeMode.Continue;

            RuleFor(request => request.Body)
                .NotNull();

            When(request => request.Body is not null, () =>
            {
                RuleFor(request => request.Body.MerchantCode)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.MerchantOrderId)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.PaymentCode)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.MerchantUserId)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.Reference)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.Signature)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.ResultCode)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.PublisherOrderId)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.IssuerCode)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.SpUserHash)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body.CustomerName)
                    .NotNull()
                    .NotEmpty();

                RuleFor(request => request.Body)
                    .Must(body => ValidSignature(configuration, body)).WithMessage("[signature] not valid");
            });
        }

        private static bool ValidSignature(IConfiguration configuration, Body body)
        {
            string apiKey = configuration["PaymentGateway:DuitkuPG:ApiKeySandbox"]!;
            string payloadSignature = $"{body.MerchantCode}{body.Amount}{body.MerchantOrderId}{body.Reference}{body.PaymentCode}{body.ResultCode}{body.PublisherOrderId}";

            byte[] keyBytes = Encoding.UTF8.GetBytes(apiKey);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payloadSignature);
            byte[] hashBytes = HMACSHA256.HashData(keyBytes, payloadBytes);
            byte[] expectedBytes = Convert.FromHexString(body.Signature);

            return CryptographicOperations.FixedTimeEquals(hashBytes, expectedBytes);
        }
    }
}
