var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//In Memory List of Users 
var users = new List<User>
{
    new User {Id = 1, Name = "Sara", Email = "sara@example.com", Department = "IT"},
    new User {Id = 2, Name = "Ahmad", Email = "ahmad@example.com", Department = "HR"},
};

//GET: Retrive all users
app.MapGet("/users", () =>
{
    return Results.Ok(users);
});

// GET: Retrieve a user by ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if(user == null) {return Results.NotFound();}
    return Results.Ok(user);
});

//POST: 
app.MapPost("/users",(User newUser) =>
{
    newUser.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
    users.Add(newUser);
    return Results.Created($"/users/{newUser.Id}", newUser);
});

// PUT: Update an existing user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null) { return Results.NotFound(); }

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    user.Department = updatedUser.Department;

    return Results.Ok(user);
});

// DELETE: Remove a user by ID
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null) { return Results.NotFound(); }
    users.Remove(user);
    return Results.NoContent();
});


app.Run();