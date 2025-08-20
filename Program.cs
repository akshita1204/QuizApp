using Microsoft.EntityFrameworkCore;
using QuizApp.Data;
using QuizApp.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Seed database with questions if empty
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();

    if (!dbContext.Questions.Any())
    {
        var questions = new List<Question>();

        // Question 1
        var q1Id = Guid.NewGuid();
        var q1CorrectId = Guid.NewGuid();
        questions.Add(new Question
        {
            Id = q1Id,
            Text = "What is the Capital of India?",
            CorrectOption = q1CorrectId,
            Options = new List<Option>
            {
                new() { Id = q1CorrectId, Text = "Delhi", QuestionId = q1Id },
                new() { Id = Guid.NewGuid(), Text = "Mumbai", QuestionId = q1Id },
                new() { Id = Guid.NewGuid(), Text = "New York", QuestionId = q1Id },
                new() { Id = Guid.NewGuid(), Text = "Shimla", QuestionId = q1Id }
            }
        });

        // Question 2
        var q2Id = Guid.NewGuid();
        var q2CorrectId = Guid.NewGuid();
        questions.Add(new Question
        {
            Id = q2Id,
            Text = "Which planet is known as the Red Planet?",
            CorrectOption = q2CorrectId,
            Options = new List<Option>
            {
                new() { Id = Guid.NewGuid(), Text = "Earth", QuestionId = q2Id },
                new() { Id = q2CorrectId, Text = "Mars", QuestionId = q2Id },
                new() { Id = Guid.NewGuid(), Text = "Jupiter", QuestionId = q2Id },
                new() { Id = Guid.NewGuid(), Text = "Venus", QuestionId = q2Id }
            }
        });

        // Question 3
        var q3Id = Guid.NewGuid();
        var q3CorrectId = Guid.NewGuid();
        questions.Add(new Question
        {
            Id = q3Id,
            Text = "What is the largest ocean in the world?",
            CorrectOption = q3CorrectId,
            Options = new List<Option>
            {
                new() { Id = Guid.NewGuid(), Text = "Atlantic", QuestionId = q3Id },
                new() { Id = q3CorrectId, Text = "Pacific", QuestionId = q3Id },
                new() { Id = Guid.NewGuid(), Text = "Indian", QuestionId = q3Id },
                new() { Id = Guid.NewGuid(), Text = "Arctic", QuestionId = q3Id }
            }
        });

        dbContext.Questions.AddRange(questions);
        dbContext.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Quiz}/{action=Index}/{id?}");

app.Run();
