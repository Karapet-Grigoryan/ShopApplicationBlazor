using Microsoft.EntityFrameworkCore;
using ShopApplication.BLL.Extensions;
using ShopApplication.DAL.Extensions;
using ShopApplication.DAL.Context;

namespace ShopApplication.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            // 1
            builder.Services.AddServerSideBlazor();

            builder.Services.AddDbContext<ShopDbDevContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddDalServices();
            builder.Services.AddBllServices();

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
                pattern: "{controller=Item}/{action=Index}/{id?}")
                .WithStaticAssets();
            // 2
            app.MapBlazorHub();

            app.Run();
        }
    }
}
