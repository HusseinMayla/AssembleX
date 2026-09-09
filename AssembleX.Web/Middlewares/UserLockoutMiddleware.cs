using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace AssembleX.Web.Middlewares
{
    public class UserLockoutMiddleware
    {
        private readonly RequestDelegate _next;

        public UserLockoutMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await userManager.FindByIdAsync(userId);
                    if (user != null && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
                    {
                        await signInManager.SignOutAsync();

                        var path = context.Request.Path.Value?.ToLower() ?? "";
                        if (!path.StartsWith("/account/login") && !path.StartsWith("/account/logout"))
                        {
                            if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || path.StartsWith("/api"))
                            {
                                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                                context.Response.ContentType = "application/json";
                                await context.Response.WriteAsJsonAsync(new { error = "This account has been blocked by an administrator." });
                                return;
                            }

                            context.Response.Redirect("/Account/Login?blocked=true");
                            return;
                        }
                    }
                }
            }

            await _next(context);
        }
    }

    public static class UserLockoutMiddlewareExtensions
    {
        public static IApplicationBuilder UseUserLockoutCheck(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserLockoutMiddleware>();
        }
    }
}
