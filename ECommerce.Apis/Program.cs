
using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Contexts;
using ECommerce.Infrastructure.DataSeeding;
using Microsoft.EntityFrameworkCore;
using ECommerce.Infrastructure.Repository;
using ECommerce.Infrastructure;
using ECommerce.Apis.Helpers;

namespace ECommerce.Apis
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Navigation 
            builder.Services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });

            // Add services to the container.


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ADD dbcontext to the container
            builder.Services.AddDbContext<ECommerceContext>(options =>

            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
            );

            


            // ask clr  for create obj from generic repo   but  in the program I determine the scope through the service
            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));

            builder.Services.AddScoped<IBrandRepo, BrandRepo>();


            builder.Services.AddScoped<ITypeRepo, TypeRepo>();

            builder.Services.AddAutoMapper(typeof(MappingProfiles));


            var app = builder.Build();

            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;

            var _dbcontext = services.GetRequiredService<ECommerceContext>();
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();

            try
            {
                _dbcontext.Database.Migrate();
                DataSeeding.AddData(_dbcontext);
            }
            catch(Exception e)
            {
                var logger = loggerFactory.CreateLogger<Program>();

                logger.LogError(e, "there is error ocuired when applying Migration");

            }




            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
