using MinimalApiWithFilters.Filters;
using MinimalApiWithFilters.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add controllers and register filters
builder.Services.AddControllers(options =>
{
    // Register the action filter globally
    options.Filters.Add<CustomActionFilter>();

    // Register the exception filter globally
    options.Filters.Add<CustomExceptionFilter>();
});

// Add minimal swagger for convenience (optional)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Use the custom request logging middleware - this will log every incoming request
app.UseRequestLogging();

// use swagger when in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
