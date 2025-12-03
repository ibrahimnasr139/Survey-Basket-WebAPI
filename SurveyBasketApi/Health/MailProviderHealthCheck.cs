using MailKit.Net.Smtp;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SurveyBasketApi.Settings;

namespace SurveyBasketApi.Health
{
    public class MailProviderHealthCheck : IHealthCheck
    {
        private readonly MailSettings options;

        public MailProviderHealthCheck(IOptions<MailSettings> options)
        {
            this.options = options.Value;
        }
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                using(var smtp = new SmtpClient())
                {
                    smtp.Connect(options.Host, options.Port);
                    smtp.Authenticate(options.Mail, options.Password);

                    return await Task.FromResult(HealthCheckResult.Healthy());
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(HealthCheckResult.Unhealthy(exception: ex));
            }
        }
    }
}
