using StudyLens.Api.Middleware;

namespace StudyLens.Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApiMiddleware(this WebApplication app)
    {
        // Global exception handling must be first
        app.UseMiddleware<ExceptionHandlerMiddleware>();

        // Request/response logging
        app.UseMiddleware<RequestLoggingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "StudyLens API v1");
                options.RoutePrefix = "swagger";
                options.DisplayRequestDuration();
                options.EnableDeepLinking();
            });
        }

        app.UseCors(CorsPolicy.AllowFrontend);
        app.UseHttpsRedirection();

        // Auth middleware slots (populated in a later task)
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}
