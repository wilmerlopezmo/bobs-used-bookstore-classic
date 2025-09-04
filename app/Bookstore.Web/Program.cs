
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
using Newtonsoft.Json.Serialization;
using System.Data.Entity.SqlServer;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add database connection from Web.config
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
            }

// Register DbContext manually since we're using EF6 not EF Core
            builder.Services.AddScoped<System.Data.Entity.DbContext>(provider => {
                // Create and return your DbContext instance
                // This will be configured in your actual DbContext class
                return null; // Replace with actual DbContext instantiation
            });

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options =>
                {
                    // Add global filters (equivalent to FilterConfig.RegisterGlobalFilters)
                    // You would add your global filters here
                });

            // Add application settings from Web.config
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment() || builder.Configuration["AppSettings:Environment"] == "Development")
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Configure global exception handling (equivalent to Application_Error)
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "Unhandled exception");

                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "text/html";
                    await context.Response.WriteAsync("<h1>An error occurred</h1>");
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                // Register routes (equivalent to RouteConfig.RegisterRoutes)
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Add area routing if needed
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class AppSettings
    {
        public string Environment { get; set; }
        public string ServicesAuthentication { get; set; }
        public string ServicesDatabase { get; set; }
        public string ServicesFileService { get; set; }
        public string ServicesImageValidationService { get; set; }
        public string ServicesLoggingService { get; set; }
        public AuthenticationCognito AuthenticationCognito { get; set; }
        public Files Files { get; set; }
    }

    public class AuthenticationCognito
    {
        public string LocalClientId { get; set; }
        public string AppRunnerClientId { get; set; }
        public string MetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class Files
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }
}