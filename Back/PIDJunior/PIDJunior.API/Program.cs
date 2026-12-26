
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PIDJunior.API.Middlewares;
using PIDJunior.API.Services;
using PIDJunior.BLL.Services;
using PIDJunior.DAL.Database;
using PIDJunior.DAL.Database.Seeders;
using PIDJunior.DAL.Repositories;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace PIDJunior.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter()
                    );
                });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization : Enter : 'Bearer <token>'"
                });
                c.AddSecurityRequirement(c => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", c)] = new List<string>()
                });
                
            });

            #region Repositories
            builder.Services.AddScoped<UserRepository>();
            builder.Services.AddScoped<GenreRepository>();
            builder.Services.AddScoped<AuthorRepository>();
            builder.Services.AddScoped<SeriesRepository>();
            builder.Services.AddScoped<MangaRepository>();
            builder.Services.AddScoped<GoodieRepository>();
            builder.Services.AddScoped<GoodieTypeRepository>();
            builder.Services.AddScoped<ShoppingCartRepository>();
            builder.Services.AddScoped<ProductRepository>();
            builder.Services.AddScoped<AddressRepository>();
            builder.Services.AddScoped<OrderRepository>();
            builder.Services.AddScoped<ProductRepository>();
            #endregion

            #region Services
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<GenreService>();
            builder.Services.AddScoped<AuthorService>();
            builder.Services.AddScoped<SeriesService>();
            builder.Services.AddScoped<MangaService>();
            builder.Services.AddScoped<GoodieService>();
            builder.Services.AddScoped<GoodieTypeService>();
            builder.Services.AddScoped<ShoppingCartService>();
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddScoped<ProductService>();
            builder.Services.AddScoped<ImageService>();
            #endregion

            #region Seeders
            builder.Services.AddScoped<UserSeeder>();
            builder.Services.AddScoped<GoodieTypeSeeder>();
            builder.Services.AddScoped<GoodieSeeder>();
            builder.Services.AddScoped<SeriesSeeder>();
            builder.Services.AddScoped<AuthorSeeder>();
            builder.Services.AddScoped<GenreSeeder>();
            builder.Services.AddScoped<MangaSeeder>();
            #endregion

            builder.Services.AddCors(service =>
            {
                service.AddPolicy("FFA", policy =>
                {
                    policy.AllowAnyOrigin();
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                });
            });

            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(option =>
            {
                option.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),

                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],

                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],

                    ValidateLifetime = true,
                };
            });

            builder.Services.AddDbContext<PIDJuniorContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var userSeeder = scope.ServiceProvider.GetService<UserSeeder>();
                userSeeder!.Seed();

                var goodieTypeSeeder = scope.ServiceProvider.GetService<GoodieTypeSeeder>();
                goodieTypeSeeder!.Seed();

                var goodieSeeder = scope.ServiceProvider.GetService<GoodieSeeder>();
                goodieSeeder!.Seed();

                var genreSeeder = scope.ServiceProvider.GetService<GenreSeeder>();
                genreSeeder!.Seed();

                var authorSeeder = scope.ServiceProvider.GetService<AuthorSeeder>();
                authorSeeder!.Seed();

                var seriesSeeder = scope.ServiceProvider.GetService<SeriesSeeder>();
                seriesSeeder!.Seed();

                var mangaSeeder = scope.ServiceProvider.GetService<MangaSeeder>();
                mangaSeeder!.Seed();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("FFA");

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseStaticFiles();

            var culture = new CultureInfo("en-US");

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(culture),
                SupportedCultures = [culture],
                SupportedUICultures = [culture]
            });

            app.MapControllers();

            app.Run();
        }
    }
}
