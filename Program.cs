using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.Data.Identity;
using TrainingCenterManagement.API.Exceptions;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Middleware;
using TrainingCenterManagement.API.Models.Identity;
using TrainingCenterManagement.API.Services;
using TrainingCenterManagement.API.Settings;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var appName = builder.Configuration["AppInfo:Name"];

var appMode = builder.Configuration.GetValue<string>(
    "AppInfo:Mode");

var supportEmail =
    builder.Configuration["AppInfo:SupportEmail"];

var version =
    builder.Configuration.GetValue<string>("AppInfo:Version");

var maximumRetries =
    builder.Configuration.GetValue<int>("AppInfo:MaximumRetries");

Console.WriteLine($"App Name: {appName}");
Console.WriteLine($"App Mode: {appMode}");
Console.WriteLine($"Support Email: {supportEmail}");
Console.WriteLine($"Version: {version}");
Console.WriteLine($"Maximum Retries: {maximumRetries}");

Console.WriteLine(
    $"Environment: {builder.Environment.EnvironmentName}");

var connectionString =
    builder.Configuration.GetConnectionString("TrainingCenterEF")
    ?? throw new InvalidOperationException(
        "TrainingCenterEF connection string was not found."
    );

builder.Services.AddDbContext<TrainingCenterDbContext>(
    options =>
        options.UseSqlServer(connectionString)
);
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        // User settings
        options.User.RequireUniqueEmail = true;

        // Password settings
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // Lockout settings
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);

        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.AllowedForNewUsers = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<TrainingCenterDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));

builder.Services.AddScoped<ITokenService, TokenService>();

var jwtSettings = builder.Configuration
    .GetSection(JwtSettings.SectionName)
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT settings are missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
    jwtSettings.ExpirationMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT settings are invalid.");
}

var jwtKeyBytes = Convert.FromBase64String(
    jwtSettings.SecretKey);

if (jwtKeyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT signing key must contain at least 32 bytes.");
}

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(jwtKeyBytes),

                ValidateLifetime = true,
                RequireExpirationTime = true,

                ClockSkew = TimeSpan.FromSeconds(30),

                NameClaimType = "name",
                RoleClaimType = "role"
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("TrainingStaff", policy =>
    {
        policy.RequireRole("Admin", "Instructor");

        policy.RequireClaim("department", "Training");
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("LoginPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",

            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,

                Window = TimeSpan.FromMinutes(1),

                QueueLimit = 0,

                AutoReplenishment = true
            }));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await IdentityRoleSeeder.SeedAsync(
        scope.ServiceProvider);
}

// Logging middleware must come first to capture all requests.
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Training Center API v1");
    });
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("FrontendPolicy");

app.UseRateLimiter();


app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
