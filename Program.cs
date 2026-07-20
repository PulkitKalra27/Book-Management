using Book_Management.Infrastructure.IServices;
using Book_Management.Infrastructure.Services;
using Book_Management.Context;
using Book_Management.Models;
using Book_Management.ViewModels;
using Book_Management.Mappings;
namespace Book_Management
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IBookRetriever, BookRetriever>();
            builder.Services.AddScoped<IAuthorRetriever, AuthorRetriever>();
            builder.Services.AddDbContext<BookDBContext>();
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(Book_Management.Mappings.MappingProfile).Assembly);
            });
            var app = builder.Build();

            //// Configure the HTTP request pipeline.
            //if (!app.Environment.IsDevelopment())
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            //    app.UseHsts();
            //}

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=BookProduct}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
