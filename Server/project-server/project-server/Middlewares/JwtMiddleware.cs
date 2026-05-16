using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace p_server.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // שילוב: בדיקה מי המשתמש
            var userName = context.User.Identity?.IsAuthenticated == true
                           ? context.User.Identity.Name
                           : "Guest";

            _logger.LogInformation("--- פנייה חדשה התקבלה ---");
            _logger.LogInformation($"זמן: {DateTime.Now:HH:mm:ss} | משתמש: {userName}"); // הוספנו כאן את המשתמש
            _logger.LogInformation($"נתיב: {context.Request.Method} {context.Request.Path}");

            try
            {
                await _next(context);
                _logger.LogInformation($"תשובה מהשרת: {context.Response.StatusCode}");
                _logger.LogInformation("---------------------------");
            }
            catch (Exception ex)
            {
                _logger.LogError("!!! שגיאה התגלתה !!!");
                _logger.LogError($"משתמש: {userName} | הודעה: {ex.Message}"); // תיעוד מי גרם לשגיאה
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // הגדרת קוד שגיאה 500 (שגיאת שרת כללית)
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "אופס! משהו השתבש בצד השרת. השגיאה תועדה בלוגים שלנו.",
                Detailed = exception.Message // בשלב הפיתוח זה עוזר לראות מה השגיאה
            };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(response, options);

            return context.Response.WriteAsync(json);
        }
    }
}