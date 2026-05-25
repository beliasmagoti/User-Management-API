using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware pipeline configuration (order matters!)
// 1. Error handling middleware - must be first to catch exceptions from all downstream middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication middleware - validate tokens before allowing access
app.UseMiddleware<TokenAuthenticationMiddleware>();

// 3. Logging middleware - logs requests after auth validation
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
