using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register in-memory user service as singleton
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// Middleware pipeline (in order of execution)
// 1. Error handling — must be outermost to catch all downstream exceptions
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Authentication — reject unauthorized requests before any processing
app.UseMiddleware<TokenAuthenticationMiddleware>();

// 3. Logging — log only authenticated, valid requests and their responses
app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 4. Controllers — actual endpoint routing
app.MapControllers();

app.Run();
