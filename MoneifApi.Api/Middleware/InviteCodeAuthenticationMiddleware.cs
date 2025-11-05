using MoneifApi.Api.Attributes;
using MoneifApi.Application.Interfaces;
using System.Reflection;

namespace MoneifApi.Api.Middleware;

public class InviteCodeAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceProvider _serviceProvider;

    public InviteCodeAuthenticationMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
    {
        _next = next;
        _serviceProvider = serviceProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var requiresAuth = endpoint?.Metadata.GetMetadata<RequireInviteCodeAttribute>() != null;

        if (requiresAuth)
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new { message = "Authorization header required" });
                return;
            }

            var inviteCode = authHeader["Bearer ".Length..].Trim();
            
            using var scope = _serviceProvider.CreateScope();
            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
            
            var validationResult = await authService.ValidateInviteCodeAsync(inviteCode);
            
            if (!validationResult.Valid)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(validationResult);
                return;
            }

            context.Items["UserId"] = validationResult.UserId;
            context.Items["InviteCode"] = inviteCode;
        }

        await _next(context);
    }
}