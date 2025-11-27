using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pronia.DAL;
using Pronia.Models;
using Pronia.Services;
using System;

namespace Pronia
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>

            {
                options.Password.RequiredUniqueChars = 1;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = true;


                options.User.RequireUniqueEmail = true;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
            }



            ).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

            builder.Services.AddSession(option =>
            
               { option.IOTimeout = TimeSpan.FromMinutes(5); }
           ) ;
            
            
            
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(opt =>opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            builder.Services.AddScoped<LayoutService>();
            
            var app = builder.Build();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
              name: "Default",

              pattern: "{area:exists}/{controller=home}/{action=index}/{id?}"

              );
            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "Default",

                pattern: "{controller=home}/{action=index}/{id?}"

                );

            app.Run();
        }
    }
}