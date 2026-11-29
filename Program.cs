using Microsoft.EntityFrameworkCore;
using test.Date;

namespace test
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbcontext>(
                options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Apply migrations on startup so a fresh hosted database is ready automatically.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbcontext>();
                for (var attempt = 1; ; attempt++)
                {
                    try
                    {
                        db.Database.Migrate();
                        break;
                    }
                    catch (Exception) when (attempt < 6)
                    {
                        // Give the database a few seconds if it is still starting.
                        await Task.Delay(TimeSpan.FromSeconds(3));
                    }
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=SupScriptions}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
