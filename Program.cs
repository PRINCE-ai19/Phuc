using Microsoft.EntityFrameworkCore;

using TMDT_NC.Models.Entity;
using TMDT_NC.Service;

namespace TMDT_NC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<PublicService>();

            
            builder.Services.AddDbContext<ShopQlContext>(options =>
            {
                string connection = builder.Configuration.GetConnectionString("SanPhamTheThaoContext");
                options.UseSqlServer(connection);
            });

            builder.Services.AddSession();
            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();
            app.UseSession();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
