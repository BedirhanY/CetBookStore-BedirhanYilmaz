using CetBookStore.Data;
using CetBookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CetBookStore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));
                
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<CetUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();

                if (!context.Categories.Any())
                {
                    var defaultCategory = new Category { Name = "Roman" };
                    context.Categories.Add(defaultCategory);
                    context.SaveChanges();

                    if (!context.Books.Any())
                    {
                        context.Books.Add(new Book
                        {
                            Title = "Örnek Kitap 1",
                            Author = "Yazar 1",
                            Price = 150,
                            PublicationDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CategoryId = defaultCategory.Id,
                            Description = "Test açıklaması"
                        });
                        context.Books.Add(new Book
                        {
                            Title = "Örnek Kitap 2",
                            Author = "Yazar 2",
                            Price = 200,
                            PublicationDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CategoryId = defaultCategory.Id,
                            Description = "Test açıklaması 2"
                        });
                        context.SaveChanges();
                    }
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}