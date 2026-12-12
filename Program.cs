var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

var students = new List<Student>
{
    new(1, "Arun", "arun@example.com", "CSE"),
    new(2, "Priya", "priya@example.com", "IT"),
    new(3, "Kiran", "kiran@example.com", "ECE")
};

app.MapGet("/api/students", () => Results.Ok(students));

app.MapGet("/api/students/{id:int}", (int id) =>
{
    var student = students.FirstOrDefault(s => s.Id == id);
    return student is null ? Results.NotFound() : Results.Ok(student);
});

app.MapPost("/api/students", (Student newStudent) =>
{
    if (students.Any(s => s.Id == newStudent.Id))
        return Results.Conflict($"A student with ID {newStudent.Id} already exists.");

    students.Add(newStudent);
    return Results.Created($"/api/students/{newStudent.Id}", newStudent);
});

app.MapDelete("/api/students/{id:int}", (int id) =>
{
    var student = students.FirstOrDefault(s => s.Id == id);
    if (student is null)
        return Results.NotFound();

    students.Remove(student);
    return Results.NoContent();
});

app.Run();

public record Student(int Id, string Name, string Email, string Department);
