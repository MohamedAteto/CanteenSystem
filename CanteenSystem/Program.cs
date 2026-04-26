using CanteenSystem.Data;
using CanteenSystem.Reposatories.Implementation;
using CanteenSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CanteenSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbCotext>(o => 
            o.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

            builder.Services.AddScoped<IUser, UserRepo>();
            builder.Services.AddScoped<IStaff, StaffRepo>();
                builder.Services.AddScoped<IFoodItem, FoodItemRepo>();
                builder.Services.AddScoped<IOrder, OrderRepo>();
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
