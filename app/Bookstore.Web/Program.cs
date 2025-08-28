
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources (equivalent to web.config settings)
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews(options => {
                // Register global filters (equivalent to FilterConfig.RegisterGlobalFilters)
                // Add any global filters here if needed
            })
            .AddNewtonsoftJson(options => {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

            // Register areas
            builder.Services.AddRazorPages();

            // Configure Entity Framework 6 (not EF Core)
            // This registers the connection string from configuration
            builder.Services.AddScoped<DbContext>(provider => {
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                // You would replace this with your actual DbContext implementation
                // return new YourDbContext(connectionString);
                return null; // Replace with actual DbContext initialization
            });

            // Add bundling services (equivalent to BundleConfig.RegisterBundles)
            // ASP.NET Core uses built-in bundling and minification
            // You can add WebOptimizer or other bundling packages if needed

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            var environment = app.Configuration["Environment"] ?? "Production";
            if (environment == "Development" || app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Configure global error handling
            app.UseExceptionHandler(errorApp => {
                errorApp.Run(async context => {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "Unhandled exception");

                    await context.Response.WriteAsync("An error occurred. Please try again later.");
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Configure routes (equivalent to RouteConfig.RegisterRoutes)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Map area routes
            app.MapAreaControllerRoute(
                name: "areas",
                areaName: "{area}",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }

        // Helper methods to retrieve configuration values (similar to ConfigurationManager in .NET Framework)
        public static string GetAppSetting(string key)
        {
            return Configuration[key];
        }

        public static string GetConnectionString(string name)
        {
            return Configuration.GetConnectionString(name);
        }
    }
}