
using Microsoft.EntityFrameworkCore;
using SignalR.Businnes.Layer.Abstract;
using SignalR.Businnes.Layer.Services;
using SignalR.Data.Acces.Layer.Abstract;
using SignalR.Data.Acces.Layer.Concrete;
using SignalR.Data.Acces.Layer.EntitiyFreamwork;
using SignalR.Data.Acces.Layer.Repositories;
using SignalR.Entitiy.Layer.Entities;
using System.Reflection;

namespace SignalRApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();
            builder.Services.AddDbContext<SignalRDbContext>(x =>
            {
                x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), option =>
                {
                    option.MigrationsAssembly(Assembly.GetAssembly(typeof(SignalRDbContext)).GetName().Name);
                });
            });
           builder.Services.AddScoped<IGenericService<About>,GenericManager<About>>();
           builder.Services.AddScoped<IGenericDal<About>,GenericRepository<About>>();
            builder.Services.AddControllers();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            


            app.Run();
        }
    }
}
