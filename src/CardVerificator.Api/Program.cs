using CardVerificator.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddMemoryCache();

builder.Services.AddSwagger();
builder.Services.AddSecurity(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwaggerDocs();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapHealthChecks("healthz");
app.MapControllers();

app.Run();
