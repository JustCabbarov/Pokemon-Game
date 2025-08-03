
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using PokemonApi.Application.Profiles;
using PokemonApi.Application.Services;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Repository;
using PokemonApi.Persistence.Data;
using PokemonApi.Persistence.Repository;
using PokemonApi.Presentation.Hubs;

namespace PokemonApi.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<PokemonDbContext>(options =>
          options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true; // opsiyonel
    });





            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped(typeof(IGenericService<,>), typeof(GenericService<,>));
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IUnityOfWork, UnityOfWork>();
            builder.Services.AddScoped<IPokemonRepository, PokemonRepository>();
            builder.Services.AddScoped<IPokemonService, PokemonService>();
            builder.Services.AddScoped<IBadgeService, BadgeService>();
            builder.Services.AddScoped<IBadgeRepository, BadgeRepository>();
            builder.Services.AddScoped<IGymService, GymService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IGymRepository, GymRepository>();
            builder.Services.AddScoped<ITournamentIthemService, TournamnetIthemService>();
            builder.Services.AddScoped<ITournamentService, TournamentService>();
            builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
            builder.Services.AddScoped<ITournamentBattleRepository, TournamentBattleRepository>();
            builder.Services.AddScoped<ITournamentBattleSservice, TournamentBattleService>();
            builder.Services.AddScoped<IBattleService, BattleService>(); 
            builder.Services.AddScoped<IBattleServiceMultiPlayer, BattleServiceMultiPlayer>();
            builder.Services.AddScoped<IRealTimeNotifier, SignalRNotifier>();
            builder.Services.AddSingleton<RoomStorage>();


            builder.Services.AddSignalR();


            builder.Services.AddControllers()
               .AddJsonOptions(options =>
               {
               
               
                   options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never;
               });
            builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });


            builder.Services.AddAutoMapper(typeof(CustomProfiles).Assembly);

            // AddCors konfiqurasiyas?
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend",
                    policy =>
                    {
                        policy.WithOrigins("http://127.0.0.1:5501") // S?nin frontend URL-in
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials(); // SignalR üçün vacibdir
                    });
            });



            var app = builder.Build();

            app.UseStaticFiles(); 
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(Directory.GetCurrentDirectory(), "uploads")),
                RequestPath = "/uploads"
            });

            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("AllowFrontend");

            app.UseAuthorization();

            app.MapHub<BattleHub>("/battlehub");
            app.MapControllers();

            app.Run();
        }
    }
}
