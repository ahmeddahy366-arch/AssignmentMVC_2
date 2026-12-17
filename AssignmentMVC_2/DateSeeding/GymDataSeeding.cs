using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using Azure.Core.Serialization;
using System.Runtime.Serialization;
using System.Text.Json;

namespace AssignmentMVC_2.DateSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedDataAsync(GymDbContext gymDbContext,string DataPath,CancellationToken ct =default)
        {
            try
            {
                if (!gymDbContext.Plans.Any())
                {
                    var plans = MigrationDataSeeding<Plan>("Plans.json", DataPath);
                    gymDbContext.Plans.UpdateRange(plans);
                     await gymDbContext.SaveChangesAsync();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                
            }
           

        }
        public static  IEnumerable<T> MigrationDataSeeding<T>(string NameFile,string FolderPath)
        {
            var FilePath=Path.Combine(FolderPath, NameFile);
            if(!File.Exists(FilePath))
            {
                throw new FileNotFoundException($"File '{NameFile}' not found in folder '{FolderPath}'.");
            }
            var JsonData=File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            
            };

            return  JsonSerializer.Deserialize<IEnumerable<T>>(JsonData, options) ?? [];





        }
    }
}
