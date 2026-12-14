using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.MailDtos;
using AFP.Fusion.Costing.Dependency;
using AFP.Fusion.Procurment.Dependency;
using AFP.Fusion.RnD.Dependency;
using AFP.Repository.IRepository.NotificationServiceRepository;
using ALF_Fusion.Dependency;
using ALF_Fusion.DependencyContainer;
using ALF_Fusion.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

ConfigureServices(builder);


bool enableSwagger = builder.Configuration.GetValue<bool>("EnableSwagger");

if (enableSwagger)
{
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "ALF_Fusion API",
            Version = "v1"
        });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });
}

var app = builder.Build();

ConfigureApp(app);

app.Run();

void ConfigureServices(WebApplicationBuilder builder)
{
    //if (!builder.Environment.IsDevelopment())
    //{
    //    builder.WebHost.ConfigureKestrel(options =>
    //    {
    //        options.Listen(IPAddress.Any, 9099);
    //    });
    //}
    builder.Services.AddSignalR();

    ConfigureControllers(builder);

    builder.Services.AddEndpointsApiExplorer();
    ConfigureSwagger(builder);

    builder.Services.AddMemoryCache();

    builder.Services.Configure<EmailSettingsDtos>(builder.Configuration.GetSection("EmailSettings"));

    builder.Services.AddControllers()
      .AddJsonOptions(options =>
      {
          options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
          options.JsonSerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
      });


    ConfigureDatabase(builder);
    ConfigureAuthentication(builder);
    ConfigureCors(builder);
    //ConfigureRateLimiter(builder);

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddHttpClient();

    #region Register Dependency Services

    DependencyInversion.RegisterServices(builder.Services);
    DependencyInversionUser.RegisterServices(builder.Services); 
    DependencyInversionRnD.RegisterServices(builder.Services);
    DependencyInversionProcurment.RegisterServices(builder.Services);
    DependencyInversionCosting.RegisterServices(builder.Services);

    #endregion

    builder.Services.AddHostedService<MonthlyJobService>();

    //builder.Services.AddHostedService<UserGroupsCacheRefreshService>();
    //builder.Services.AddHostedService<UserGroupsChangeTracker>();
}

void ConfigureControllers(WebApplicationBuilder builder)
{
    if (builder.Environment.IsProduction())
    {
        builder.Services.AddControllers(options =>
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
            options.Filters.Add(new AuthorizeFilter(policy));
        });      
    }
    else if(builder.Environment.IsStaging())
    {
        builder.Services.AddControllers(options =>
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
            options.Filters.Add(new AuthorizeFilter(policy));
        });
    }
    else
    {
        builder.Services.AddControllers();
    }
}

void ConfigureSwagger(WebApplicationBuilder builder)
{
    if (!builder.Environment.IsProduction()) 
    {
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "ALF_Fusion API", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "bearer",
                Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }
}

void ConfigureDatabase(WebApplicationBuilder builder)
{
    var environment = builder.Environment;

    string connectionString = builder.Configuration.GetConnectionString("Development");
    if (environment.IsProduction())
    {
        connectionString = builder.Configuration.GetConnectionString("Production");
    }
    else if (environment.IsStaging())
    {
        connectionString = builder.Configuration.GetConnectionString("Staging");
    }
    else
    {
        connectionString = builder.Configuration.GetConnectionString("Development");
    }
    builder.Services.AddDbContext<ALFGRPDB>(options => options.UseSqlServer(connectionString));
    //var connectionString = builder.Configuration.GetConnectionString(builder.Environment.IsProduction() ? "Production":"Development");
    //builder.Services.AddDbContext<ALFGRPDB>(options => options.UseSqlServer(connectionString));
}

void ConfigureAuthentication(WebApplicationBuilder builder)
{
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/NotificationHub"))
                    {
                        context.Token = accessToken;
                    }
                    return Task.CompletedTask;
                }
            };
            
        });
}

void ConfigureCors(WebApplicationBuilder builder)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowedOrigins", corsBuilder =>
        {
            var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
            if (allowedOrigins != null && allowedOrigins.Length > 0)
            {
                corsBuilder.WithOrigins(allowedOrigins)
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
            }
            else
            {
               
                corsBuilder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();

               
                builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
                var logger = LoggerFactory.Create(config =>
                {
                    config.AddConfiguration(builder.Configuration.GetSection("Logging"));
                }).CreateLogger<Program>();
                logger.LogWarning("No allowed origins specified in configuration. Falling back to AllowAnyOrigin(), which is not recommended for production.");
            }
        });
    });
}
void ConfigureRateLimiter(WebApplicationBuilder builder)
{
    builder.Services.AddRateLimiter(options =>
    {
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.User.Identity?.Name ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 100,
                    QueueLimit = 0,
                    Window = TimeSpan.FromSeconds(10)
                }));
    });
}

void ConfigureApp(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    ConfigureSwaggerUI(app);

    if (enableSwagger)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.RoutePrefix = "swagger";
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "ALF_Fusion API v1");
        });
    }

    app.UseMiddleware<ExceptionMiddleware>();
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseCors("AllowedOrigins");
    app.UseAuthentication();
    app.UseAuthorization();
    //app.UseRateLimiter();

    app.UseMiddleware<UserActivityLoggingMiddleware>();
    app.MapControllers();
   
    

    app.MapHub<NotificationHub>("/NotificationHub");
}

void ConfigureSwaggerUI(WebApplication app)
{
    if (!builder.Environment.IsProduction())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.InjectStylesheet("/swagger-ui/SwaggerDark.css");
            c.RoutePrefix = "swagger";
        });
    }    
}