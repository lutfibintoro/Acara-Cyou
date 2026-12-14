using Hangfire;

namespace WebServer.Extensions
{
    public static class ApplicationHangfireSetup
    {
        public static IServiceCollection AddApplicationHangfireSetup(this IServiceCollection services)
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseInMemoryStorage()
                .UseSerializerSettings(new Newtonsoft.Json.JsonSerializerSettings()
                {
                    ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
                    NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
                }));

            services.AddHangfireServer();

            return services;
        }
    }
}
