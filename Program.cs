
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.OpenApi.Models;
using ToyStoreAPI.Data;
using ToyStoreAPI.Helpers;

namespace ToyStoreAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var allowAnyOriginPolicy = "_allowAnyOrigin";

            // Add services to the container.
            builder.Services.AddScoped<DBSeeder>();
            builder.Services.AddScoped<ToyService>();
            builder.Services.AddControllers();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("v1", new OpenApiInfo { Title = "ToyStoreAPI", Version = "v1" });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                option.IncludeXmlComments(xmlPath);
            });

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(
                    name: allowAnyOriginPolicy,
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            // DB en memoria
            builder.Services.AddDbContext<ToyStoreContext>(options =>
            {
                options.ConfigureWarnings(warnOpts =>
                {
                    warnOpts.Ignore(InMemoryEventId.TransactionIgnoredWarning);
                });

                options.UseInMemoryDatabase(databaseName: "ToyStore");
            });

            var app = builder.Build();

            app.UseCors(allowAnyOriginPolicy);

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();

            app.MapControllers();
            app.UseSeedDB();

            // 👇 IMPORTANTE: escuchar en todas las interfaces
            app.Run("http://0.0.0.0:5181");
        }
    }
}
