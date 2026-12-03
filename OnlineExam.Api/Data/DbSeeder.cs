using Microsoft.EntityFrameworkCore;
using OnlineExam.Api.Entities;

namespace OnlineExam.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync();

        // 1. Demo Öğretmen
        var teacher = await context.Users.FirstOrDefaultAsync(u => u.Email == "teacher@nku.edu.tr");
        if (teacher == null)
        {
            teacher = new User
            {
                FullName = "Dr. Ahmet Yılmaz",
                Email = "teacher@nku.edu.tr",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                Role = "Teacher"
            };
            context.Users.Add(teacher);
            await context.SaveChangesAsync();
        }

        // 2. Demo Öğrenci
        var student = await context.Users.FirstOrDefaultAsync(u => u.Email == "student@nku.edu.tr");
        if (student == null)
        {
            student = new User
            {
                FullName = "Ayşe Demir",
                Email = "student@nku.edu.tr",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                Role = "Student"
            };
            context.Users.Add(student);
            await context.SaveChangesAsync();
        }

        // 3. Örnek Sınavlar ve Sorular (Sadece hiç sınav yoksa ekle)
        if (!await context.Exams.AnyAsync())
        {
            var webExam = new Exam
            {
                Title = "BMB315 Web Programlama Vize",
                Description = "REST API, HTTP durum kodları, JWT ve React temelleri.",
                DurationMinutes = 20,
                IsActive = true,
                TeacherId = teacher.Id,
                Questions = new List<Question>
                {
                    new()
                    {
                        QuestionText = "Bir kaynak başarıyla oluşturulduğunda REST API hangi HTTP durum kodunu dönmelidir?",
                        OptionA = "200 OK",
                        OptionB = "201 Created",
                        OptionC = "204 No Content",
                        OptionD = "400 Bad Request",
                        CorrectOption = "B",
                        Points = 25
                    },
                    new()
                    {
                        QuestionText = "Yetkilendirme (Authorization) hatasında sunucu hangi durum kodunu döner?",
                        OptionA = "403 Forbidden",
                        OptionB = "404 Not Found",
                        OptionC = "500 Internal Server Error",
                        OptionD = "202 Accepted",
                        CorrectOption = "A",
                        Points = 25
                    },
                    new()
                    {
                        QuestionText = "Sunucudan istemciye tek yönlü canlı veri akışı sağlayan standart hangisidir?",
                        OptionA = "FTP",
                        OptionB = "SMTP",
                        OptionC = "Server-Sent Events (SSE)",
                        OptionD = "DNS",
                        CorrectOption = "C",
                        Points = 25
                    },
                    new()
                    {
                        QuestionText = "Şifreleri veritabanında güvenli saklamak için hangisi kullanılır?",
                        OptionA = "Base64 Encode",
                        OptionB = "Plain Text",
                        OptionC = "URL Encode",
                        OptionD = "BCrypt Hashing",
                        CorrectOption = "D",
                        Points = 25
                    }
                }
            };

            var dbExam = new Exam
            {
                Title = "Veritabanı Yönetim Sistemleri Quiz",
                Description = "İlişkisel veritabanı, Foreign Key ve SQL temelleri.",
                DurationMinutes = 15,
                IsActive = true,
                TeacherId = teacher.Id,
                Questions = new List<Question>
                {
                    new()
                    {
                        QuestionText = "İki tablo arasında ilişki kurmak için kullanılan anahtar hangisidir?",
                        OptionA = "Foreign Key",
                        OptionB = "Check Constraint",
                        OptionC = "View",
                        OptionD = "Trigger",
                        CorrectOption = "A",
                        Points = 50
                    },
                    new()
                    {
                        QuestionText = "SQL Injection saldırılarını önlemenin en etkili yolu nedir?",
                        OptionA = "String birleştirme",
                        OptionB = "Parametreli sorgular / ORM",
                        OptionC = "Tablo adlarını gizleme",
                        OptionD = "Sadece GET kullanma",
                        CorrectOption = "B",
                        Points = 50
                    }
                }
            };

            var archivedExam = new Exam
            {
                Title = "Algoritmalar ve Veri Yapıları (Arşiv)",
                Description = "Geçmiş döneme ait pasif sınav örneği (filtreleme testi için).",
                DurationMinutes = 30,
                IsActive = false,
                TeacherId = teacher.Id
            };

            context.Exams.AddRange(webExam, dbExam, archivedExam);
            await context.SaveChangesAsync();
        }
    }
}
