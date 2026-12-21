using System.Text.Json.Serialization;
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.Exceptions;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Middleware;
using TrainingCenterManagement.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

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
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("TrainingStaff", policy =>
    {
        policy.RequireRole("Admin", "Instructor");

        policy.RequireClaim("department", "Training");
    });
});

var app = builder.Build();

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

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
