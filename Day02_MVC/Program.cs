// This code was made by Eng Saif :)
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;

namespace Day02_MVC
{
    public class Program
    {
        // the html part i did most of it as i'm not very good at it :( 
        public static void Main(string[] args)
        {
            // make builder
            var builder = WebApplication.CreateBuilder();

            // add MVC [Multi Ways]
            #region Configration Services
            builder.Services.AddMvc(); // Full MVC stack (controllers + Razor views + API features). Legacy all-in-one
            builder.Services.AddMvcCore(); // Bare-bones MVC kernel only. You add extras yourself.
            builder.Services.AddRazorPages(); // Razor Pages only (no controllers).
            builder.Services.AddControllers(); // API controllers only (no views).
            builder.Services.AddControllersWithViews(); // Controllers + views, no Razor Pages. 
            #endregion

            // build app
            var app = builder.Build();
            //app.Configuration => twsal beha l appsettings.json w l environment variables w kman l command line args
            // dev route
            #region Configure
                // enable routing
                app.UseRouting();


            if (app.Environment.IsDevelopment())
                app.UseDeveloperExceptionPage(); // detailed error page
            //{
            // variable segment
            //app.MapGet("/Movies/GetMovies/10", async context =>
            //{
            //    //var name = context.GetRouteValue("name");
            //    await context.Response.WriteAsync($"Hello from index !");
            //});
            //}

            // ^ ... $ => regex it will start and end with this
            //Id:regex(^\\d{{2}}$)?
            app.MapControllerRoute(
                name:"Default",
                pattern: "{controller=Movies}/{action=Index}/{Id:int?}/{name:alpha}"// U can make the defults in the pattern
                //defaults:new {action="Index", controller = "Movies"},
                //constraints:new {Id = @"\d{2}" } // Only INT with 2 digits d => digit
                );

            app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Privacy}/{id?}");


            if (app.Environment.IsDevelopment())
            {
            app.MapGet("/", async context =>
            {
                await context.Response.WriteAsync("Hello World!");
            });
            }
            #endregion

            // run app
            app.Run();
        }
    }
}
