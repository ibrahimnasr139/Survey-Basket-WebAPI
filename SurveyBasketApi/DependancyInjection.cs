using Hangfire;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.RateLimiting;
using SurveyBasketApi.Health;
using SurveyBasketApi.Settings;
using System.Threading.RateLimiting;

namespace SurveyBasketApi
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddDependancies(this IServiceCollection services , IConfiguration configuration)
        {
            // Add Configuration Of CORS
            var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>();
            services.AddCors(options =>
                options.AddDefaultPolicy(policy => 
                    policy.WithOrigins(allowedOrigins!)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                )
            );

            // Register Services In DIContainer [Collection Services]
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPollRepository, PollRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IQuestionRepository, QuestionRepository>();
            services.AddScoped<IVoteRepository, VoteRepository>();
            services.AddScoped<IResultRepository, ResultRepository>();
            services.AddScoped<IEmailSender, EmailService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();


            services.AddDataBase(configuration)
                    .AddAutoMapper()
                    .AddFluentValidation()
                    .AddIdentity()
                    .AddAuthenticationConfig(configuration)
                    .AddExceptionHandler<GlobalExceptionHandeling>()
                    .AddProblemDetails()
                    .AddHangFireConfig(configuration);

            // Add Redis Cache Settings
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("RedisConnection");
            });
            services.AddHybridCache();

            // Read Configuration Of Mail Settings From appsettings.cs
            services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));

            // Add HttpContextAccessor
            services.AddHttpContextAccessor();

            // Add HealthCheck Service 
            services.AddHealthChecks()
                .AddSqlServer(name: "database", connectionString: configuration.GetConnectionString("DefaultConnection")!)
                .AddHangfire(options => { options.MinimumAvailableServers = 1; })
                .AddCheck<MailProviderHealthCheck>(name: "mail Service");

            // Add RateLimiting Service
            services.AddRateLimiter(ratelimiteroptions =>
            {
                ratelimiteroptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                // -------> IP Address Limiter
                ratelimiteroptions.AddPolicy(policyName: "IpLimit", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString(),
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 2,
                            Window = TimeSpan.FromSeconds(30)
                        }
                     )
                );

                // -------> User Limiter
                ratelimiteroptions.AddPolicy(policyName: "UserLimit", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.User.Identity?.Name?.ToString(),
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 2,
                            Window = TimeSpan.FromSeconds(30)
                        }
                     )
                );

                //-------> Concurrency Limiter
                ratelimiteroptions.AddConcurrencyLimiter(policyName: "concurrency", options =>
                {
                    options.PermitLimit = 2;
                    options.QueueLimit = 1;
                    options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                });

            });

            return services;
        }
       
        private static IServiceCollection AddDataBase(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options => 
                        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            
            return services;
        }

        private static IServiceCollection AddAutoMapper(this IServiceCollection services)
        {
            // Add AutoMapper In DIContainer [Collection Services]
            services.AddAutoMapper(typeof(Program));

            return services;
        }

        private static IServiceCollection AddFluentValidation(this IServiceCollection services)
        {
            // Add FluentValidation In DIContainer [Collection Services]
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<PollRequestValidator>();

            return services;
        }

        private static IServiceCollection AddIdentity(this IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser,ApplicationRole>()
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

            // Configuration Of Identity 
            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 8;
                options.SignIn.RequireConfirmedEmail = true;
                options.User.RequireUniqueEmail = true;
            });

            return services;
        }

        private static IServiceCollection AddAuthenticationConfig(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddSingleton<IJwtProvider, JwtProvider>();

            // To Bind Options Pattern With Configuration And to Verify ValidtaionDataAnnotaion
            services.AddOptions<JwtOptions>()
                    .BindConfiguration(JwtOptions.SectionName)
                    .ValidateDataAnnotations();


            services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
            services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();


            var jwtsettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtsettings?.Issuer,
                    ValidAudience = jwtsettings?.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtsettings?.Key!))
                };
            });

            return services;
        }
    
        private static IServiceCollection AddHangFireConfig(this IServiceCollection services , IConfiguration configuration)
        {
            // Add Hangfire Service
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection"))
            );

            // Add the processing Server as IHostedService
            services.AddHangfireServer();

            return services;    
        }
    }
}
