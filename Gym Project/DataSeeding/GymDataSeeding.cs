using Gym_Project.Contexts;
using Gym_Project.Entities;
using System.Text.Json;

namespace Gym_Project.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext , string seedPath , CancellationToken ct = default)
        {
            if (!dbContext.plans.Any())
            {
                try
                {
                    // Load data file From JSON File ==> Table DB

                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);

                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                }
            }
        }
        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName , string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                 throw new FileNotFoundException("Seeding Failed"); 
            }
            // Read File
            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            // Convert from JSON to Collection
           return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
