namespace WebApiCore;

/// <summary>The web API itself, kept apart from Service Fabric hosting so it can be tested.</summary>
public static class WebApi
{
    public static WebApplication Build(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers().AddApplicationPart(typeof(WebApi).Assembly);

        var app = builder.Build();
        app.MapControllers();

        return app;
    }
}
