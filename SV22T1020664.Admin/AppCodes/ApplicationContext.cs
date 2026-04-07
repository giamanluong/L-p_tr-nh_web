using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace SV22T1020664.Admin
{
    /// <summary>
    /// Lớp cung cấp các tiện ích liên quan đến ngữ cảnh của ứng dụng web
    /// </summary>
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;
        private static IWebHostEnvironment? _webHostEnvironment;
        private static IConfiguration? _configuration;
        private const string COOKIE_PREFIX = "SV22T1020664.Admin.";

        /// <summary>
        /// Khởi tạo ngữ cảnh ứng dụng (Gọi hàm này trong Program.cs)
        /// </summary>
        public static void Configure(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static HttpContext? HttpContext => _httpContextAccessor?.HttpContext;
        public static IWebHostEnvironment? WebHostEnvironment => _webHostEnvironment;
        public static IConfiguration? Configuration => _configuration;
        public static string BaseURL => $"{HttpContext?.Request.Scheme}://{HttpContext?.Request.Host}/";
        public static string WWWRootPath => _webHostEnvironment?.WebRootPath ?? string.Empty;
        public static string ApplicationRootPath => _webHostEnvironment?.ContentRootPath ?? string.Empty;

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
            catch
            {
            }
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
            catch
            {
            }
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
            catch
            {
            }
        }

        /// <summary>
        /// Ghi dữ liệu vào Cookie (được tuần tự hóa sang JSON)
        /// </summary>
        public static void SetSessionData(string key, object value)
        {
            try
            {
                if (value == null)
                {
                    RemoveData(key);
                    return;
                }

                string sValue = JsonConvert.SerializeObject(value);
                if (string.IsNullOrEmpty(sValue) || sValue == "null")
                {
                    RemoveData(key);
                    return;
                }

                HttpContext?.Response.Cookies.Append(BuildCookieKey(key), sValue, CreateCookieOptions());
            }
            catch
            {
            }
        }

        /// <summary>
        /// Đọc dữ liệu từ Cookie và giải tuần tự hóa
        /// </summary>
        public static T? GetSessionData<T>(string key) where T : class
        {
            try
            {
                string sValue = HttpContext?.Request.Cookies[BuildCookieKey(key)] ?? string.Empty;
                if (!string.IsNullOrEmpty(sValue))
                {
                    return JsonConvert.DeserializeObject<T>(sValue);
                }
            }
            catch
            {
            }
            return null;
        }

        public static string GetConfigValue(string name)
        {
            return _configuration?[name] ?? string.Empty;
        }

        public static T GetConfigSection<T>(string name) where T : new()
        {
            var value = new T();
            _configuration?.GetSection(name).Bind(value);
            return value;
        }

        public static int PageSize
        {
            get
            {
                var val = GetConfigValue("PageSize");
                return int.TryParse(val, out int result) ? result : 20;
            }
        }
    }
}