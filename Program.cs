using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
var apiToken = builder.Configuration["ApiToken"];
if (string.IsNullOrWhiteSpace(apiToken))
{
    throw new InvalidOperationException("ApiToken configuration is required.");
}

var app = builder.Build();

//In Memory List of Users 
var users = new List<User>
{
    new User {Id = 1, Name = "Sara", Email = "sara@example.com", Department = "IT"},
    new User {Id = 2, Name = "Ahmad", Email = "ahmad@example.com", Department = "HR"},
};

// Track the next available user ID
int nextId = users.Any() ? users.Max(u => u.Id) + 1 : 1;

// Error Handling Middleware
app.Use(async (context, next) =>
{
    try
    {
        await next.Invoke();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {context.Request.Method} {context.Request.Path} - 500");
        Console.WriteLine($"Error Message: {ex.Message}");

        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.StatusCode = 500;

        await context.Response.WriteAsJsonAsync(new
        {
            error = "Internal server error."
        });
    }
});

// Authentication Middleware
app.Use(async (context, next) =>
{
    var token = context.Request.Headers["Authorization"].ToString();

    if (token != $"Bearer {apiToken}")
    {
        context.Response.StatusCode = 401;
        Console.WriteLine($"{context.Request.Method} {context.Request.Path} - 401");
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Unauthorized."
        });

        return;
    }

    await next.Invoke();
});

// Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");

    await next.Invoke();

    Console.WriteLine($"Response: {context.Response.StatusCode}");
});

//GET: Retrive all users
app.MapGet("/users", () => { return Results.Ok(users); });

// GET: Retrieve a user by ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
    {
        return Results.NotFound(new
        { error = "User not found." });
    }
    return Results.Ok(user);
});

// POST: Add a new user
app.MapPost("/users", (User newUser) =>
{
    if (!IsValidUser(newUser))
    {
        return Results.BadRequest(new { error = "Invalid user data." });
    }
    newUser.Id = nextId++;
    users.Add(newUser);
    return Results.Created($"/users/{newUser.Id}", newUser);
});

// PUT: Update an existing user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
    {
        return Results.NotFound(new { error = "User not found." });
    }
    if (!IsValidUser(updatedUser))
    {
        return Results.BadRequest(new { error = "Invalid user data." });
    }

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    user.Department = updatedUser.Department;

    return Results.Ok(user);
});

// DELETE: Remove a user by ID
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
    {
        return Results.NotFound(new
        {
            error = "User not found."
        });
    }
    users.Remove(user);
    return Results.NoContent();
});

app.Run();

// Validate user input
bool IsValidUser(User user)
{
    if (string.IsNullOrWhiteSpace(user.Name)) { return false; }
    if (user.Name.Length > 100) { return false; }

    if (string.IsNullOrWhiteSpace(user.Email)) { return false; }
    if (user.Email.Length > 254) { return false; }

    if (!new EmailAddressAttribute().IsValid(user.Email)) { return false; }

    if (string.IsNullOrWhiteSpace(user.Department)) { return false; }
    if (user.Department.Length > 100) { return false; }

    return true;
}