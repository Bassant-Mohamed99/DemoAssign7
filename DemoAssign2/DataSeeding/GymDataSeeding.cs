using DemoAssign2.Context;
using DemoAssign2.Enteties;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DemoAssign2.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task seedAsync(GymDbContext dbContext, string seedFilePath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                    var plans = LoadDataFromJsonFile<Plans>("Plans.json", seedFilePath);
                    var existingNames = await dbContext.Plans.Select(p => p.PlanName).ToListAsync(ct);
                    var newPlans = plans.Where(p => !existingNames.Contains(p.PlanName)).ToList();
                if (newPlans.Count > 0)
                {
                    dbContext.Plans.AddRange(newPlans);
                    logger.LogInformation("Seeded {count} plans.", newPlans.Count);
                }
                if(dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed");
            }


        }


        public static List<T> LoadDataFromJsonFile<T>(string fileName, string FolderPath)
        {
            var filePath = Path.Combine(FolderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"seed data file not found: {filePath}");
            }
            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
               options.Converters.Add(new JsonStringEnumConverter());
                return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
            }
        }

    }
