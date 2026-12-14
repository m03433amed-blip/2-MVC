using Gym_Project.Contexts;
using Gym_Project.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project
{
    public static class ProgramExtension
    {
         public static async Task<WebApplication> MigrateAndSeed(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();  // update-database
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            // After Build => Container already created     

            await GymDataSeeding.SeedAsync(dbContext, folderPath);
            return app;
        }
    }
}
