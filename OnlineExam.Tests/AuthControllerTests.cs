using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OnlineExam.Api.Controllers;
using OnlineExam.Api.Data;
using OnlineExam.Api.DTOs;
using OnlineExam.Api.Services;

namespace OnlineExam.Tests;

public class AuthControllerTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static JwtService CreateJwtService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "SuperSecretTestKeyForUnitTestingOnly123456!",
                ["Jwt:Issuer"] = "OnlineExamApi",
                ["Jwt:Audience"] = "OnlineExamClient"
            })
            .Build();

        return new JwtService(config);
    }

    [Fact]
    public async Task Register_ShouldReturn201AndHashPassword_WhenEmailIsUnique()
    {
        using var context = CreateInMemoryContext();
        var controller = new AuthController(context, CreateJwtService());

        var dto = new RegisterDto
        {
            FullName = "Test Öğrenci",
            Email = "test.student@nku.edu.tr",
            Password = "Password123!",
            Role = "Student"
        };

        var result = await controller.Register(dto);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);

        var response = Assert.IsType<AuthResponseDto>(objectResult.Value);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
        Assert.Equal("Student", response.Role);

        var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Email == "test.student@nku.edu.tr");
        Assert.NotNull(savedUser);
        Assert.NotEqual("Password123!", savedUser!.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", savedUser.PasswordHash));
    }

    [Fact]
    public async Task Register_ShouldReturn400_WhenEmailAlreadyExists()
    {
        using var context = CreateInMemoryContext();
        var controller = new AuthController(context, CreateJwtService());

        var dto = new RegisterDto
        {
            FullName = "İlk Kullanıcı",
            Email = "duplicate@nku.edu.tr",
            Password = "Password123!",
            Role = "Student"
        };

        await controller.Register(dto);
        var secondResult = await controller.Register(dto);

        Assert.IsType<BadRequestObjectResult>(secondResult);
    }

    [Fact]
    public async Task Login_ShouldReturn200WithJwtToken_WhenCredentialsAreValid()
    {
        using var context = CreateInMemoryContext();
        var controller = new AuthController(context, CreateJwtService());

        await controller.Register(new RegisterDto
        {
            FullName = "Öğretmen Test",
            Email = "teacher.test@nku.edu.tr",
            Password = "Password123!",
            Role = "Teacher"
        });

        var result = await controller.Login(new LoginDto
        {
            Email = "teacher.test@nku.edu.tr",
            Password = "Password123!"
        });

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
        Assert.Equal("Teacher", response.Role);
    }

    [Fact]
    public async Task Login_ShouldReturn401_WhenPasswordIsIncorrect()
    {
        using var context = CreateInMemoryContext();
        var controller = new AuthController(context, CreateJwtService());

        await controller.Register(new RegisterDto
        {
            FullName = "Öğrenci Test",
            Email = "wrongpass@nku.edu.tr",
            Password = "Password123!",
            Role = "Student"
        });

        var result = await controller.Login(new LoginDto
        {
            Email = "wrongpass@nku.edu.tr",
            Password = "WrongPassword!"
        });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
