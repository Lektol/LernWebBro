
using LernWebBro.Repository;
using LernWebBro.UsersDTO;
using Microsoft.EntityFrameworkCore;

namespace LernWebBro
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string connectionString = "Host=localhost;Port=5432;Database=Database;Username=postgres;Password=1234";
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddValidation();
            builder.Services.AddScoped<UserService>();

            builder.Services.AddScoped<IUserRepository, UserRepository>();

            builder.Services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(connectionString));
            var app = builder.Build();

            app.MapPost("/api/user", async (CreateUserDTO user,UserService userService) =>
            {
                var userResponce = await userService.CreateUserAsync(user);
                if (userResponce == null)
                {
                    return Results.BadRequest("Эмэйл уже занят");
                }
                return Results.Created("/api/user/" + userResponce.Id, userResponce);
            });

            app.MapGet("/api/user/{id}", async (string id, UserService userService) =>
            {
                var userResponce = await userService.GetByIdAsync(id);
                if(userResponce == null) return Results.BadRequest("Эмэйл уже занят");
                return Results.Ok(userResponce);
            });

            app.Run();
        }
    }
}