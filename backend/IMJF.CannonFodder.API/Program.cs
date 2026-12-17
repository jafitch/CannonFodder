using IMJF.CannonFodder.API.Helpers;
using IMJF.CannonFodder.API.Hubs;
using IMJF.CannonFodder.API.Services;
using IMJF.Utility;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Ui.Core.Extensions;
using Serilog.Ui.MsSqlServerProvider.Extensions;
using Serilog.Ui.Web.Extensions;
using System.Reflection;

public class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        //string keyVaultName = builder.Configuration["CannonFodder:KeyVaultName"]!;
        //string connectString = KeyVaultClient.GetSecret(keyVaultName, "CannonFodder-ConnectionString").Result;
        string connectString = builder.Configuration.GetConnectionString("GroupProjectConnection")!;
        //if (connectString == null)
        //{
        //    connectString = builder.Configuration.GetConnectionString("CannonFodderConnection")!;
        //}

        builder.Services.AddDbContextPool<CannonFodderEntities>(options =>
        {
            options.UseSqlServer(connectString);
            //options.UseLazyLoadingProxies();
        });

        builder.Services.AddControllers();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "CannonFodder API",
                Description = "An ASP.NET Core Web API for managing CannonFodder items",
                TermsOfService = new Uri("https://example.com/terms"),
                Contact = new OpenApiContact
                {
                    Name = "Jeff Fitch",
                    Email = "300068437@fvtc.edu",
                    Url = new Uri("https://example.com/contact")
                },
                License = new OpenApiLicense
                {
                    Name = "Example License",
                    Url = new Uri("https://example.com/license")
                }
            });
            c.SwaggerDoc("v2", new OpenApiInfo
            {
                Version = "v2",
                Title = "CannonFodder API 2",
                Description = "An ASP.NET Core Web API for managing CannonFodder items 2",
                TermsOfService = new Uri("https://example.com/terms"),
                Contact = new OpenApiContact
                {
                    Name = "Jeff Fitch",
                    Email = "300068437@fvtc.edu",
                    Url = new Uri("https://www.rushlakeconsulting.net")
                },
                License = new OpenApiLicense
                {
                    Name = "License",
                    Url = new Uri("https://example.com/license")
                }
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            c.IncludeXmlComments(xmlPath);

        });

        builder.Services.AddSignalR()
            .AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.PropertyNamingPolicy = null;
            });

        string? jwtSecret = builder.Configuration["AppSettings:Secret"];
        if (string.IsNullOrWhiteSpace(jwtSecret))
        {
            string? keyVaultName = builder.Configuration["CannonFodder:KeyVaultName"];
            if (!string.IsNullOrWhiteSpace(keyVaultName))
            {
                try
                {
                    jwtSecret = KeyVaultClient.GetSecret(keyVaultName, "CannonFodder-JwtSecret").Result;
                }
                catch
                {
                }
            }
        }

        if (string.IsNullOrWhiteSpace(jwtSecret))
        {
            throw new InvalidOperationException("JWT secret was not configured. Set AppSettings:Secret locally or configure Key Vault access.");
        }

        builder.Services.Configure<AppSettings>(options => options.Secret = jwtSecret);
        builder.Services.AddScoped<IUserService, UserService>();

        //builder.Services.AddSerilogUi(options =>
        //{
        //    options.UseSqlServer(opt => opt.WithConnectionString(connectString).WithTable("Logs"));
        //});
        var configSettings = new ConfigurationBuilder()
       .AddJsonFile("appsettings.json")
       .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configSettings)
            .CreateLogger();

        builder.Services
            .AddLogging(c => c.AddDebug())
            .AddLogging(c => c.AddSerilog())
            .AddLogging(c => c.AddEventLog())
            .AddLogging(c => c.AddConsole());

        //builder.Services.AddMvc(options =>
        //{
        //    options.Conventions.Add(new Microsoft.AspNetCore.Mvc.A pplicationModels.ApiExplorerGroupConvention("v1", "v2"));
        //    options.Conventions.Add(new Microsoft.AspNetCore.Mvc.ApplicationModels.ApiExplorerGroupConvention("v2", "v2"));
        //});
        builder.Services.AddHttpClient<GeminiService>();
        var app = builder.Build();

        app.Logger.LogWarning("Starting CannonFodder API..." + " {UserId}", "System");

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || true)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<JwtMiddleware>();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();


        app.MapControllers();
        //app.UseSerilogUi(options => options
        //    .WithRoutePrefix("my-test")
        //    .HideSerilogUiBrand());
        app.MapHub<CannonFodderHub>("/cannonfodderhub");

        app.Run();
    }
}