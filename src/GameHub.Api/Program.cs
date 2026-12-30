using GameHub.Infrastructure.Configuration;

const string ClientCorsPolicy = "GameHubClient";
var builder = WebApplication.CreateBuilder(args);

// DI
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddControllers();

// Swagger
builder.Services.AddSwaggerGen();

// CORS
string[] allowedOrigins =
    builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddPolicy(
        ClientCorsPolicy,
        policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()
    )
);

var app = builder.Build();
app.UseCors(ClientCorsPolicy);
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();

public partial class Program { }
