using ExpressionCalculator.Api.Interfaces;
using ExpressionCalculator.Api.Middleware;
using ExpressionCalculator.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Register custom services
builder.Services.AddScoped<IExpressionEvaluator, ExpressionEvaluator>();
builder.Services.AddScoped<CalculationService>();

// Add OpenAPI support (.NET 10 built-in)
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    // Enable OpenAPI
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
