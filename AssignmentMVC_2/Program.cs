using Assignment_MVC_2.Context;
using AssignmentMVC_2.Repositorys.Classes;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.Services.Classes;
using Microsoft.EntityFrameworkCore;
using AssignmentMVC_2.Profiles;
using Microsoft.AspNetCore.Identity;
using AssignmentMVC_2.Settings;

namespace AssignmentMVC_2
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IplanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipResporty, MemberShipResporty>();
            builder.Services.AddScoped<IplanService,PlanService>();
            builder.Services.AddScoped<IMemberServces, MemberSerivces>();
            builder.Services.AddScoped<IMembersRepositry, MembersRepositry>();
            builder.Services.AddScoped<ITrainerServces, TrainerService>();
            builder.Services.AddScoped<ITrainerRapositry, TrainerRapositry>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped(typeof(IGenericIntreface<>), typeof(GenericInterface<>));
            builder.Services.AddScoped<ISessionRepositry, SessionRepositry>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IAnalyticService, AnalyticService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Lockout.MaxFailedAccessAttempts = 5;
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromHours(5);

            })
                .AddEntityFrameworkStores<GymDbContext>()
                .AddDefaultTokenProviders();
            builder.Services.Configure<DataProtectionTokenProviderOptions>(option =>
            {
                option.TokenLifespan = TimeSpan.FromHours(2);
                });
            builder.Services.AddScoped<IMailServices, MailServices>();

            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSetting")

            );
            builder.Services.AddAutoMapper(opt=>
            {
                opt.AddProfile<MemberProfile>();
            });

            builder.Services.AddDbContext<GymDbContext>(option=>
            option.UseSqlServer(builder.Configuration.GetConnectionString("DefualtConnection"))
            );

            var app = builder.Build();
            await app.MigrationsAndDataSedding();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
