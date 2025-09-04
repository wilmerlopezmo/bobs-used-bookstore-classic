using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using Autofac;
using System;
using Microsoft.Owin.Security.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Configure logging
            ConfigureLogging();

            // Configure application settings
            ConfigureConfiguration();

            // Configure dependency injection
            ConfigureDependencyInjection(app);

            // Configure authentication
            ConfigureAuthentication(app);
        }

        private void ConfigureLogging()
        {
            try
            {
                // Configure NLog
                var config = new NLog.Config.LoggingConfiguration();

                // Add console target
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;
                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to initialize logging: {ex.Message}");
            }
        }

        private void ConfigureConfiguration()
        {
            // Configuration setup code would go here
            // For now, just a placeholder
        }

        private void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                var builder = new ContainerBuilder();

                // Register services
                // Example: builder.RegisterType<YourService>().As<IYourService>();

                // Build the container
                var container = builder.Build();

                // Set the dependency resolver for OWIN
                app.UseAutofacMiddleware(container);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure dependency injection: {ex.Message}");
            }
        }

        private void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication middleware
                app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
                {
                    ClientId = "default-client-id",
                    Authority = "https://login.microsoftonline.com/common",
                    ResponseType = OpenIdConnectResponseType.CodeIdToken,
                    Scope = "openid profile email",
                    TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true
                    },
                    Notifications = new OpenIdConnectAuthenticationNotifications
                    {
                        AuthenticationFailed = context =>
                        {
                            context.HandleResponse();
                            context.Response.Redirect("/Error?message=" + context.Exception.Message);
                            return System.Threading.Tasks.Task.FromResult(0);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure authentication: {ex.Message}");
            }
        }
    }
}