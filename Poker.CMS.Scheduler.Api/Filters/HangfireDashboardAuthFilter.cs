using System.Net.Http.Headers;
using System.Text;
using Hangfire.Dashboard;

namespace Poker.CMS.Scheduler.Api.Filters
{
    public class HangfireDashboardAuthFilter : IDashboardAuthorizationFilter
    {
        private readonly BasicAuthAuthorizationFilterOptions _options;

        public HangfireDashboardAuthFilter(BasicAuthAuthorizationFilterOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            var authHeader = httpContext.Request.Headers["Authorization"];

            if (authHeader.ToString().StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                var parameter = AuthenticationHeaderValue.Parse(authHeader).Parameter;
                var credentialBytes = Convert.FromBase64String(parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
                var username = credentials[0];
                var password = credentials[1];

                return _options.Users.Any(user =>
                    user.Login == username &&
                    user.PasswordClear == password);
            }

            httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire Dashboard\"";
            httpContext.Response.StatusCode = 401;
            return false;
        }
    }

    public class BasicAuthAuthorizationFilterOptions
    {
        public bool RequireSsl { get; set; }
        public bool SslRedirect { get; set; }
        public bool LoginCaseSensitive { get; set; }
        public BasicAuthAuthorizationUser[] Users { get; set; }
    }

    public class BasicAuthAuthorizationUser
    {
        public string Login { get; set; }
        public string PasswordClear { get; set; }
    }

}
