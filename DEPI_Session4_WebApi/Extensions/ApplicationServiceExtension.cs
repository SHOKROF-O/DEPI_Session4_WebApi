using DEPI_Session4_WebApi.Infrastructure.Data;
using DEPI_Session4_WebApi.Infrastructure.Interceptors;
using DEPI_Session4_WebApi.Filters;
using DEPI_Session4_WebApi.Helper;
using DEPI_Session4_WebApi.Middleware;
using DEPI_Session4_WebApi.Repositories;
using DEPI_Session4_WebApi.Services;
using Microsoft.EntityFrameworkCore;

namespace DEPI_Session4_WebApi.Extensions
{
    public static class ApplicationServiceExtension
    {
        public const string CorsPolicyName = "ConfigurationOrigins";

        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Session 01 - EF Core + Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{typeof(ApplicationServiceExtension).Assembly.GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
            });

            services.AddDbContext<LibraryDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection"));
                // Session 03 - Interceptors
                options.AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor());
            });
            #endregion

            #region Session 02 - AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AuthorProfile>();
                cfg.AddProfile<BorrowerProfile>();
                cfg.AddProfile<LoanProfile>();
            });
            #endregion

            #region Session 03 - Repository + Service
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IBorrowerService, BorrowerService>();
            services.AddScoped<ILoanService, LoanService>();
            #endregion

            #region Session 04 - Middlewares, Filters, CORS
            services.AddTransient<RequestIdHeaderMiddleware>();

            services.AddScoped<ActionExecutionLoggingFilter>();
            services.AddScoped<ActionTimingFilter>();
            services.AddScoped<ExceptionHandlingFilter>();

            var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            services.AddCors(options =>
                options.AddPolicy(CorsPolicyName, policy =>
                {
                    // only the origins in appsettings can call the API from a browser
                    if (corsOrigins.Length > 0)
                        policy.WithOrigins(corsOrigins);

                    policy.AllowAnyHeader().AllowAnyMethod();
                }));
            #endregion

            return services;
        }
    }
}
