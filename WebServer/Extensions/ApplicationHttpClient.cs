using System.Text;

namespace WebServer.Extensions
{
    public static partial class ApplicationHttpClient
    {
        public static IServiceCollection AddApplicationHttpClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient(ConstantHttpName.DuitkuPG, configureClient =>
            {
                configureClient.BaseAddress = new Uri(configuration["PaymentGateway:DuitkuPG:BaseAddress"]!);
                configureClient.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            services.AddHttpClient(ConstantHttpName.BrevoEmail, configureClient =>
            {
                configureClient.BaseAddress = new Uri(configuration["ApplicationEmail:Brevo:BaseAddress"]!);
                configureClient.DefaultRequestHeaders.Add("Accept", "application/json");
                configureClient.DefaultRequestHeaders.Add("Api-Key", configuration["ApplicationEmail:Brevo:ApiKey"]);
            });

            services.AddHttpClient(ConstantHttpName.MailjetEmail, configureClient =>
            {
                string user = configuration["ApplicationEmail:Mailjet:ApiKey"]!;
                byte[] bytesUser = Encoding.UTF8.GetBytes(user);
                string base64User = Convert.ToBase64String(bytesUser);

                configureClient.BaseAddress = new Uri(configuration["ApplicationEmail:Mailjet:BaseAddress"]! + "/v3.1/send");
                configureClient.DefaultRequestHeaders.Add("Accept", "application/json");
                configureClient.DefaultRequestHeaders.Add("Authorization", $"Basic {base64User}");
            });

            return services;
        }
    }

    public static partial class ApplicationHttpClient
    {
        public static class ConstantHttpName
        {
            public static string DuitkuPG { get; } = "duitku-payment-gateway";
            public static string BrevoEmail { get; } = "brevo-email";
            public static string MailjetEmail { get; } = "mailjet-email";
        }
    }
}