using Amazon.Lambda.AspNetCoreServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace InventorySystem.API;
public class LambdaEntryPoint : APIGatewayProxyFunction
{
    protected override void Init(IWebHostBuilder builder)
    {
        builder.ConfigureServices((context, services) =>
        {
            // Add controllers
            services.AddControllers();

            // Swagger / OpenAPI
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // Custom service registrations
            ServiceRegistration.ConfigureServiceRegistration(services);
            ApplicationServiceRegistration.ConfigureApplicationService(services);
            InfrastructureServiceRegistration.AddInfrastructureServices(services, context.Configuration);
        });

        builder.Configure(app =>
        {
            // 🔹 Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "Logs/log-.txt",
                    rollingInterval: Serilog.RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            // 🔹 Exception Middleware (first)
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // 🔹 Enable Swagger (UI & JSON)
            app.UseSwagger();
            app.UseSwaggerUI();

            // 🔹 Redirect HTTP → HTTPS
            app.UseHttpsRedirection();

            // ✅ Correct order for routing & auth
            app.UseRouting();           // must come BEFORE authentication/authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // 🔹 Map Controllers
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        });
    }
}