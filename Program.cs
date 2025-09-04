using Game_zone.Services.Categories;
using Game_zone.Services.Devices;
using Game_zone.Services.Games;


namespace Game_zone
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region Add services to the container

            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationsDbContexts>(options =>

            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))

            );
            builder.Services.AddScoped<ICategoriesService, CategoriesService>();

            builder.Services.AddScoped<IDevicesService, DevicesService>();

            builder.Services.AddScoped<IGameService, GameService>();


            #endregion

            var app = builder.Build();

            
            #region Configure the HTTP request pipeline

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            #endregion
            app.Run();
        }
    }
}
