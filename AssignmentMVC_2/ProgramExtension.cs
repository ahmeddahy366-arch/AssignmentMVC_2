using Assignment_MVC_2.Context;
using AssignmentMVC_2.DateSeeding;
using Microsoft.EntityFrameworkCore;

namespace AssignmentMVC_2
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrationsAndDataSedding(this WebApplication App)
        {
           using var DbContext = App.Services.CreateScope();
           var gymDbContext = DbContext.ServiceProvider.GetRequiredService<GymDbContext>();
            if (gymDbContext.Database.GetPendingMigrations().Any())
            {
               await gymDbContext.Database.MigrateAsync();
            }
            var DataPath = Path.Combine(App.Environment.ContentRootPath,"wwwroot","File.Json");


            await GymDataSeeding.SeedDataAsync(gymDbContext, DataPath);
            return App;

        }
    }
}
