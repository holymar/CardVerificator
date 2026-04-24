namespace CardVerificator.Api.Extensions;

internal static class WebApplicationExtensions
{
    public static WebApplication UseSwaggerDocs(this WebApplication app)
    {
        if (!app.Environment.IsProduction())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "CardVerificator API");
                c.RoutePrefix = string.Empty;
            });
        }
        return app;
    }
}
