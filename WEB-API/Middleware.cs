using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using services;
using System.Threading.Tasks;
using Entities;
namespace WEB_API
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class Middleware
    {
        private readonly RequestDelegate _next;

        public Middleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IRatingBL ratingBL)
        {
            Rating rating = new Rating();
            rating.Host = httpContext.Request.Host.Host;
            rating.Method= httpContext.Request.Method;
            rating.Path=httpContext.Request.Path;
            rating.Referer = httpContext.Request.Headers.Referer;
            rating.UserAgent = httpContext.Request.Headers.UserAgent;
            rating.RecordDate=DateTime.Now;
            await ratingBL.AddRating(rating);
            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<Middleware>();
        }
    }
}
