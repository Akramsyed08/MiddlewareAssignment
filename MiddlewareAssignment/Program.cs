var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


// Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine(
        $"Request: {context.Request.Method} {context.Request.Path}");

    await next();

    Console.WriteLine(
        $"Response Status: {context.Response.StatusCode}");
});


// Error Handling Middleware
app.UseExceptionHandler("/error.html");


// HTTPS Redirection
app.UseHttpsRedirection();


// Security Headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Add(
        "Content-Security-Policy",
        "default-src 'self'; script-src 'self'; style-src 'self';");

    await next();
});


// Static Files
app.UseStaticFiles();


// Default Endpoint
app.MapGet("/", () => "Middleware App Running");

app.Run();