using CityInfo.API.DbContexts;
using CityInfo.API.Entities;
using CityInfo.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;

const string AngularClient = "AngularClient";

var builder = WebApplication.CreateBuilder(args);

// Serilog: logs naar console + dagelijks bestand in logs/
builder.Host.UseSerilog((context, loggerConfiguration) => loggerConfiguration
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/cityinfo.txt", rollingInterval: RollingInterval.Day));

builder.Services.AddControllers();

// OpenAPI-document met Bearer-token, zodat je in Scalar kan inloggen
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "City Info API",
            Version = "v1",
            Description = "Through this API you can access cities and their points of interest.",
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes.Add("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Input your Bearer token to access this API"
        });

        document.Security = [
            new OpenApiSecurityRequirement
            {
                { new OpenApiSecuritySchemeReference("Bearer"), [] }
            }
        ];

        return Task.CompletedTask;
    });
});

// fouten krijgen vast JSON-formaat (ProblemDetails)
builder.Services.AddProblemDetails();

// ?? throw → als connection string ontbreekt, meteen crashen ipv later te falen
builder.Services.AddDbContext<CityInfoContext>(dbContextOptions =>
    dbContextOptions.UseSqlite(
        builder.Configuration["ConnectionStrings:CityInfoDBConnectionString"]
            ?? throw new InvalidOperationException("ConnectionStrings:CityInfoDBConnectionString is missing from configuration.")));

builder.Services.AddScoped<ICityInfoRepository, CityInfoRepository>();
builder.Services.AddScoped<IPointOfInterestService, PointOfInterestService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICityService, CityService>();

// stateless → één instantie voor de hele app
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddAutoMapper(config => { },
    AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Authentication:Issuer"],
            ValidAudience = builder.Configuration["Authentication:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(builder.Configuration["Authentication:SecretForKey"]
                    ?? throw new InvalidOperationException("Authentication:SecretForKey is missing from configuration.")))
        };
    });

// Angular (localhost:4200) mag de API aanspreken
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularClient, policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("X-Pagination");
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CityInfoContext>();
    await CityInfoSeeder.SeedAsync(context);
}

if (app.Environment.IsDevelopment())
{
    // API-documentatie alleen lokaal
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("City Info API")
            .WithTheme(ScalarTheme.Solarized)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
            .AddPreferredSecuritySchemes("Bearer");
    });
}
else
{
    // vangt alle fouten op
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();

// vóór authentication
app.UseCors(AngularClient);

// wie ben je? → token wordt gelezen
app.UseAuthentication();

// wat mag je?
app.UseAuthorization();

app.MapControllers();

app.Run();