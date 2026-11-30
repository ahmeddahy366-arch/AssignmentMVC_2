using Assignment_MVC_2.Context;
using AssignmentMVC_2.Repositorys.Classes;
using AssignmentMVC_2.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace AssignmentMVC_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IplanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipResporty, MemberShipResporty>();
            builder.Services.AddDbContext<GymDbContext>(option=>
            option.UseSqlServer(builder.Configuration.GetConnectionString("DefualtConnection"))
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
