using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the IoC (Inversion of Control) container.

// Load the Ocelot configuration file, which defines the routes and
// the downstream services (Users.API and Movies.API).
builder.Configuration.AddJsonFile("ocelot.json");

// Register Ocelot services into the IoC container.
builder.Services.AddOcelot();

// CORS (Cross-Origin Resource Sharing): allows the Movies.Web client,
// which runs on another origin (port), to send requests to the gateway.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder => builder
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.

// Must be called before Ocelot since Ocelot handles all the requests
// and the middlewares after it are not executed.
app.UseCors();

// Enables Ocelot's middleware to intercept and forward incoming
// HTTP requests.
await app.UseOcelot();

app.Run();
