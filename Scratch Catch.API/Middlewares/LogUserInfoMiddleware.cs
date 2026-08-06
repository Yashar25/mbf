namespace Scratch_Catch.API.Middlewares;
public class LogUserInfoMiddleware (RequestDelegate next) {
    public readonly RequestDelegate next = next;

    public Task Invoke (HttpContext context) {
        LogContext.PushProperty("UserName", context.User.Identity?.Name);

        return next(context);
    }
}