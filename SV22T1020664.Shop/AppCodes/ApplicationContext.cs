using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace SV22T1020664.Shop.AppCodes
{
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;
        private static IWebHostEnvironment? _environment;
        private static IConfiguration? _configuration;
        private const string COOKIE_PREFIX = "SV22T1020664.Shop.";

        public static void Configure(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment environment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
            _configuration = configuration;
        }

        public static IWebHostEnvironment? WebHostEnvironment => _environment;
        public static HttpContext? HttpContext => _httpContextAccessor?.HttpContext;

        private static string BuildCookieKey(string key) => $"{COOKIE_PREFIX}{key}";

        private static CookieOptions CreateCookieOptions(int? expireDays = 7)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = HttpContext?.Request?.IsHttps ?? false,
                Path = "/"
            };

            if (expireDays.HasValue)
                options.Expires = DateTimeOffset.UtcNow.AddDays(expireDays.Value);

            return options;
        }

        public static void SetStringData(string key, string? value, int expireDays = 7)
        {
            try
            {
                var context = HttpContext;
                if (context == null) return;

                var cookieKey = BuildCookieKey(key);
                if (string.IsNullOrWhiteSpace(value))
                {
                    context.Response.Cookies.Delete(cookieKey);
                    return;
                }

                context.Response.Cookies.Append(cookieKey, value, CreateCookieOptions(expireDays));
            }
            catch { }
        }

        public static string GetStringData(string key)
        {
            try
            {
                return HttpContext?.Request.Cookies[BuildCookieKey(key)] ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static void RemoveData(string key)
        {
            try
            {
                HttpContext?.Response.Cookies.Delete(BuildCookieKey(key));
            }
            catch { }
        }

        public static void ClearAllCookies()
        {
            try
            {
                var context = HttpContext;
                if (context == null) return;

                var cookieKeys = context.Request.Cookies.Keys
                    .Where(key => key.StartsWith(COOKIE_PREFIX, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var key in cookieKeys)
                    context.Response.Cookies.Delete(key);
            }
            catch { }
        }

        public static void SetSessionData(string key, object value)
        {
            try
            {
                if (value == null)
                {
                    RemoveData(key);
                    return;
                }

                string sValue = JsonSerializer.Serialize(value);
                if (string.IsNullOrEmpty(sValue) || sValue == "null")
                {
                    RemoveData(key);
                    return;
                }

                HttpContext?.Response.Cookies.Append(BuildCookieKey(key), sValue, CreateCookieOptions());
            }
            catch { }
        }

        public static T? GetSessionData<T>(string key) where T : class
        {
            try
            {
                string sValue = HttpContext?.Request.Cookies[BuildCookieKey(key)] ?? "";
                if (!string.IsNullOrEmpty(sValue))
                    return JsonSerializer.Deserialize<T>(sValue);
            }
            catch { }
            return null;
        }

        public static string GetConfigValue(string name) => _configuration?[name] ?? string.Empty;

        public static int PageSize
        {
            get
            {
                var val = GetConfigValue("PageSize");
                return int.TryParse(val, out int result) ? result : 12;
            }
        }
    }
}