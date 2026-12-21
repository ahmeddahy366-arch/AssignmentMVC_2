using Assignment_MVC_2.Context;
using AssignmentMVC_2.DateSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssignmentMVC_2
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrationsAndDataSedding(this WebApplication App)
        {
           using var scope = App.Services.CreateScope();
           var gymDbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            if (gymDbContext.Database.GetPendingMigrations().Any())
            {
               await gymDbContext.Database.MigrateAsync();
            }
            var DataPath = Path.Combine(App.Environment.ContentRootPath,"wwwroot","File.Json");
            var UserManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var RoleManger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();


            await GymDataSeeding.SeedDataAsync(gymDbContext, DataPath);


            await IdentityDateSeeding.SeedIdentityAsync(UserManger, RoleManger);
            return App;



          

        }






    }

   
}
