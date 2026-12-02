using Microsoft.EntityFrameworkCore;
using OnlineExam.Api.Data;
using OnlineExam.Api.Entities;

namespace OnlineExam.Tests;

public class ExamAndSubmissionTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateExam_ShouldPersistExamWithQuestions()
    {
        using var context = CreateInMemoryContext();

        var teacher = new User
        {
            FullName = "Test Öğretmen",
            Email = "t1@nku.edu.tr",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = "Teacher"
        };
        context.Users.Add(teacher);
        await context.SaveChangesAsync();

        var exam = new Exam
        {
            Title = "BMB315 Final",
            Description = "Full-stack web geliştirme final sınavı",
            DurationMinutes = 45,
            IsActive = true,
            TeacherId = teacher.Id,
            Questions = new List<Question>
            {
                new()
                {
                    QuestionText = "HTTP 201 ne anlama gelir?",
                    OptionA = "OK",
                    OptionB = "Created",
                    OptionC = "Not Found",
                    OptionD = "Forbidden",
                    CorrectOption = "B",
                    Points = 50
                }
            }
        };

        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var saved = await context.Exams.Include(e => e.Questions).FirstOrDefaultAsync(e => e.Title == "BMB315 Final");
        Assert.NotNull(saved);
        Assert.Single(saved!.Questions);
        Assert.Equal("B", saved.Questions.First().CorrectOption);
    }

    [Fact]
    public async Task FilterExams_ShouldReturnOnlyActiveExamsMatchingSearch()
    {
        using var context = CreateInMemoryContext();

        context.Exams.AddRange(
            new Exam { Title = "Web Programlama", Description = "REST API", DurationMinutes = 30, IsActive = true, TeacherId = 1 },
            new Exam { Title = "Web Güvenliği (Arşiv)", Description = "JWT", DurationMinutes = 30, IsActive = false, TeacherId = 1 },
            new Exam { Title = "Veri Yapıları", Description = "Ağaçlar", DurationMinutes = 40, IsActive = true, TeacherId = 1 }
        );
        await context.SaveChangesAsync();

        var filtered = await context.Exams
            .Where(e => e.IsActive && e.Title.Contains("Web"))
            .ToListAsync();

        Assert.Single(filtered);
        Assert.Equal("Web Programlama", filtered[0].Title);
    }

    [Fact]
    public void CalculateScore_ShouldSumPointsOnlyForCorrectAnswers()
    {
        var questions = new List<Question>
        {
            new() { Id = 1, CorrectOption = "A", Points = 25 },
            new() { Id = 2, CorrectOption = "C", Points = 25 },
            new() { Id = 3, CorrectOption = "D", Points = 50 }
        };

        var studentAnswers = new Dictionary<int, string>
        {
            [1] = "A", // Doğru (+25)
            [2] = "B", // Yanlış (0)
            [3] = "D"  // Doğru (+50)
        };

        var totalScore = questions
            .Where(q => studentAnswers.TryGetValue(q.Id, out var ans) && ans == q.CorrectOption)
            .Sum(q => q.Points);

        var correctCount = questions
            .Count(q => studentAnswers.TryGetValue(q.Id, out var ans) && ans == q.CorrectOption);

        Assert.Equal(75, totalScore);
        Assert.Equal(2, correctCount);
    }

    [Fact]
    public async Task DeleteExam_ShouldRemoveExamFromDatabase()
    {
        using var context = CreateInMemoryContext();

        var exam = new Exam
        {
            Title = "Silinecek Sınav",
            Description = "Test",
            DurationMinutes = 15,
            IsActive = true,
            TeacherId = 1
        };
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        context.Exams.Remove(exam);
        await context.SaveChangesAsync();

        var exists = await context.Exams.AnyAsync(e => e.Id == exam.Id);
        Assert.False(exists);
    }
}
