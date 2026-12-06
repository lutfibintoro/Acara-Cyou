using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FluentResults;
using WebServer.Extensions;
using WebServer.Infrastructures.ResultError;
using WebServer.Shared.Payments.CreatePayment;

namespace WebServer.Infrastructures.Payments.CreatePayment
{
    public class DuitkuPaymentGatewayCreate : IPaymentGatewayCreate
    {
        private readonly ILogger<DuitkuPaymentGatewayCreate> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public DuitkuPaymentGatewayCreate(ILogger<DuitkuPaymentGatewayCreate> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public PaymentGatewayCreateName PaymentGatewayName => PaymentGatewayCreateName.Duitku;

        public async Task<Result<PaymentGatewayCreateResponse>> CreatePaymentAsync(PaymentGatewayCreateRequest request, CancellationToken ct)
        {
            string merchantCode = _configuration["PaymentGateway:DuitkuPG:MerchantCodeSandbox"]!;
            string apiKey = _configuration["PaymentGateway:DuitkuPG:ApiKeySandbox"]!;

            string payloadSignature = $"{merchantCode}{request.OrderId}{request.Amount}{request.CustomerEmail}{request.CodePayment}";
            byte[] keyBytes = Encoding.UTF8.GetBytes(apiKey);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payloadSignature);
            byte[] hashBytes = HMACSHA256.HashData(keyBytes, payloadBytes);
            string signature = Convert.ToHexString(hashBytes).ToLowerInvariant();

            Dictionary<string, object> requestBody = [];
            requestBody.Add("merchantCode", merchantCode);
            requestBody.Add("paymentAmount", request.Amount);
            requestBody.Add("merchantOrderId", request.OrderId);
            requestBody.Add("productDetails", request.ProductDetail);
            requestBody.Add("email", request.CustomerEmail);
            requestBody.Add("paymentMethod", request.CodePayment);
            requestBody.Add("customerVaName", request.CustomerVaName);
            requestBody.Add("returnUrl", "https://example.com");
            requestBody.Add("callbackUrl", request.CallbackUrl);
            requestBody.Add("signature", signature);
            requestBody.Add("expiryPeriod", request.ExpiredInMinute);
            requestBody.Add("signatureVersion", "2");

            var client = _httpClientFactory.CreateClient(ApplicationHttpClient.ConstantHttpName.DuitkuPG);
            using (HttpResponseMessage response = await client.PostAsJsonAsync<Dictionary<string, object>>("/v2/inquiry", requestBody, ct))
            {
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var responseBody = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>(ct);

                    if (responseBody == null)
                    {
                        return Result.Fail("Response body kosong");
                    }

                    string vaNumber = string.Empty;
                    string qrString = string.Empty;

                    if (responseBody.TryGetValue("vaNumber", out var vaElement) && vaElement.ValueKind == JsonValueKind.String)
                    {
                        vaNumber = vaElement.GetString() ?? string.Empty;
                    }

                    if (responseBody.TryGetValue("qrString", out var qrElement) && qrElement.ValueKind == JsonValueKind.String)
                    {
                        qrString = qrElement.GetString() ?? string.Empty;
                    }

                    int amount = 0;
                    if (responseBody.TryGetValue("amount", out var amt))
                    {
                        if (amt.ValueKind == JsonValueKind.String)
                        {
                            _ = int.TryParse(amt.GetString(), out amount);
                        }
                        else if (amt.ValueKind == JsonValueKind.Number)
                        {
                            amt.TryGetInt32(out amount);
                        }
                    }

                    return Result.Ok(new PaymentGatewayCreateResponse()
                    {
                        MerchantCode = responseBody.TryGetValue("merchantCode", out var mc) ? mc.GetString() ?? string.Empty : string.Empty,
                        Reference = responseBody.TryGetValue("reference", out var rf) ? rf.GetString() ?? string.Empty : string.Empty,
                        Amount = amount,
                        VaNumber = vaNumber,
                        QrString = qrString
                    });
                }
                else
                {
                    Dictionary<string, object> responseBody = (await response.Content.ReadFromJsonAsync<Dictionary<string, object>>(ct))!;
                    ThirdPartError<string> responseError = new("payment gateway", "duitku", $"{responseBody["Message"]}", FluentValidation.Severity.Error);
                    return Result.Fail<PaymentGatewayCreateResponse>(responseError);
                }
            }
        }
    }
}