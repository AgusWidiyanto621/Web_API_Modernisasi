using Bi.Sss.Modernisasi.Moneter.Application.ActionFilters;
using Bi.Sss.Modernisasi.Moneter.Application.Middlewares;
using Bi.Sss.Modernisasi.Moneter.Application.Services.Implements;
using Bi.Sss.Modernisasi.Moneter.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Moneter.Application.SharedService;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Data;
using Bi.Sss.Modernisasi.Moneter.Microservice.Builders;
using Bi.Sss.Modernisasi.Moneter.Microservice.Services.ApplicationServices;
using Bi.Sss.Modernisasi.Moneter.Microservice.Services.BackgroundServices;
using Bi.Sss.Modernisasi.Moneter.Microservice.Services.BaseServices;
using Bi.Sss.Modernisasi.Moneter.Microservice.Services.InfrastructureServices;
using Bi.Sss.Modernisasi.Moneter.Microservice.Services.LoggerServices;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;
using System.Net;
using System.Reflection;
using System.Text.Json;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var cmd = new ConfigurationBuilder().AddCommandLine(args).Build();

        #region Assembly
        var assembly = Assembly.GetExecutingAssembly();
        string assemblyName = assembly.GetName().Name!;
        string assemblyVersion = assembly.GetName().Version!.ToString();
        #endregion

        #region Custom path dari args
        string? configsPathArg = cmd["configs-path"]; // --configs-path="C:\configs\"        
        string? logsPathArg = cmd["logs-path"]; // --logs-path="C:\logs\"

        string configsPath = !string.IsNullOrWhiteSpace(configsPathArg) ? Path.GetFullPath(configsPathArg) : Path.Combine(builder.Environment.ContentRootPath, "Configs");
        string logsPath = !string.IsNullOrWhiteSpace(logsPathArg) ? Path.GetFullPath(logsPathArg) : Path.Combine(builder.Environment.ContentRootPath, "Logs");
        #endregion

        #region Load an entire directory of JSON configs
        if (Directory.Exists(configsPath))
        {
            foreach (var file in Directory.EnumerateFiles(configsPath, "*.json", SearchOption.TopDirectoryOnly))
                builder.Configuration.AddJsonFile(file, optional: true, reloadOnChange: true);
        }
        else Console.WriteLine($"[WARNING] Configs path not found: {configsPath}");
        #endregion

        #region ConfigurationBuilders
        ConfigurationBuilders.Build(builder.Configuration);
        #endregion

        #region Bind Kestrel settings from appsettings.json
        // read optional command-line parameters
        int serviceNumber = cmd.GetValue("service-number", 0);
        int basePort = cmd.GetValue("base-port", 5000);
        int? manualPort = cmd.GetValue<int?>("port");
        string? explicitUrls = cmd["urls"];

        builder.WebHost.ConfigureKestrel(options =>
        {
            // REQUIRED: Clear endpoints from appsettings.json
            //options.ListenAnyIP(0);
            options.ConfigureEndpointDefaults(_ => { });

            // PRIORITY: ENV PORT (Docker / Kubernetes)
            var envPort = Environment.GetEnvironmentVariable("PORT");

            if (!string.IsNullOrEmpty(envPort) && int.TryParse(envPort, out var portFromEnv))
            {
                options.Listen(IPAddress.Any, portFromEnv);
                Log.Information("Listening on port {Port}", portFromEnv);
                return;
            }

            // Highest priority : --urls
            if (!string.IsNullOrWhiteSpace(explicitUrls))
            {
                var urls = explicitUrls.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var url in urls)
                {
                    var uri = new Uri(url);
                    options.Listen(IPAddress.Any, uri.Port);
                    Log.Information("Listening on port {Port}", uri.Port);
                }

                return;
            }

            // Manual port override : --port 5000
            if (manualPort.HasValue)
            {
                options.Listen(IPAddress.Any, manualPort.Value);
                Log.Information("Listening on port {Port}", manualPort.Value);
                return;
            }

            // Dynamic port based on service number : --base-port 7000 --service-number 1...(n)
            if (serviceNumber > 0)
            {
                int port = basePort + serviceNumber;
                options.Listen(IPAddress.Any, port);
                Log.Information("Listening on port {Port}", port);
                return;
            }

            // Default fallback
            options.Listen(IPAddress.Any, basePort);
            Log.Information("Listening on port {Port}", basePort);
        });
        #endregion

        // Add services to the container.
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<LogPenggunaFilter>();
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        //builder.Services.AddOpenApi(options =>
        //{
        //    options.AddDocumentTransformer((document, context, ct) =>
        //    {
        //        document.Components ??= new OpenApiComponents();
        //        if (document.Components.SecuritySchemes == null)
        //            document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>();
        //        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        //        {
        //            Type = SecuritySchemeType.Http,
        //            Scheme = "bearer",
        //            BearerFormat = "JWT",
        //            Description = "Masukkan JWT access token (tanpa prefix 'Bearer ')"
        //        };
        //        return Task.CompletedTask;
        //    });
        //    options.AddOperationTransformer((operation, context, ct) =>
        //    {
        //        operation.Security ??= new List<OpenApiSecurityRequirement>();
        //        operation.Security.Add(new OpenApiSecurityRequirement
        //        {
        //            [new OpenApiSecuritySchemeReference("Bearer")] = new List<string>()
        //        });
        //        return Task.CompletedTask;
        //    });
        //});

       

        // add base services
        builder.Services.AddBaseServices();
        builder.Services.AddAppsHttpServices();

        // add logger services
        //builder.Services.AddLoggerServices(builder.Configuration);
        builder.Host.UseCustomLogger(logsPath, assemblyName);

        // cache services
        builder.Services.AddCacheServices(builder.Configuration);

        // application services
        builder.Services.AddApplicationServices(builder.Configuration);

        // infrastructure services
        builder.Services.AddInfrastructureServices(builder.Configuration);

        // background services
        builder.Services.AddBackgroundServices();

        // add health check services
        builder.Services.AddHealthChecks();

        builder.Services.AddAuthorization();

        // build services
        var app = builder.Build();

        #region Database Connection Check
        using (var scope = app.Services.CreateScope())
        {
            try
            {
                var db = scope.ServiceProvider.GetRequiredService<OracleDbContext>();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("====================================");
                Console.WriteLine($"Service : {assemblyName}");
                Console.WriteLine($"Version : {assemblyVersion}");

                if (await db.Database.CanConnectAsync())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Database : CONNECTED");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Database : NOT CONNECTED");
                }

                Console.ResetColor();
                Console.WriteLine("====================================");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("====================================");
                Console.WriteLine($"Service : {assemblyName}");
                Console.WriteLine("Database : ERROR");
                Console.WriteLine(ex.Message);
                Console.WriteLine("====================================");
                Console.ResetColor();
            }
        }
        #endregion


        // Configure the HTTP request pipeline.
        app.MapOpenApi();
        //app.MapScalarApiReference();
        #region Scalar
       // app.MapScalarApiReference();
        app.MapScalarApiReference(options =>
        {
            options
                .WithTitle($"{assemblyName} Microservice API v.{assemblyVersion}")
                .AddPreferredSecuritySchemes(["Bearer"])
                .AddHttpAuthentication("Bearer", bearer =>
                {
                    bearer.Token = string.Empty;
                });
        });
        #endregion

        #region SwaggerUI
        //Swashbuckle.AspNetCore.SwaggerUI
        //app.UseSwaggerUI();
        //app.UseSwaggerUI(options =>
        //{
        //    // This points Swagger to the JSON file generated by .NET 9
        //    options.SwaggerEndpoint("/openapi/v1.json", "v1");
        //});
        #endregion

        //app.UseCors();

        #region Map the Health Check Endpoint
        //app.MapHealthChecks("/health");
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var response = new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        description = e.Value.Description
                    }),
                    duration = report.TotalDuration
                };

                Console.WriteLine(JsonSerializer.Serialize(response));
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        });
        #endregion

        #region Serilog
        app.UseMiddleware<RequestLoggingMiddleware>();
        // Optional: Add middleware for automatic HTTP request logging
        app.UseSerilogRequestLogging();
        #endregion
        
        app.UseAuthentication();
        app.UseAuthorization();
        //app.UseMiddleware<MenuPermissionMiddleware>();
        
        app.MapControllers();

        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                var message = exception?.Message ?? "Terjadi kesalahan internal.";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response = new
                {
                    code = "ERR500",
                    message,
                    data = (object?)null
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            });
        });

        try
        {
            Log.Information("Starting {Name} version {Version}", assemblyName, assemblyVersion);

            app.MapGet("/", () => $"{assemblyName} Microservice API v.{assemblyVersion}");

            await app.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}