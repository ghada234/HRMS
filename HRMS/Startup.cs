using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Diagnostics;
using static HRMS.Controllers.JWTAuth;
using DAL;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Options;

namespace HRMS
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
            var connectionstring = Configuration.GetConnectionString("DefaultConnection");

            services.TryAddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            JwtSettings settings;
            settings = GetJwtSettings();
            services.AddSingleton(settings);



            services.AddDbContextPool<HRMSContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"))
                .EnableSensitiveDataLogging();
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.ConfigureWarnings(builder =>
                {
                    builder.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning);
                });
            });
            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 5;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
            });
            services.AddScoped<UserInfoToken>();
            services.AddScoped(typeof(Repository.IUnitOfWork<HRMSContext>), typeof(Repository.UnitOfWork<HRMSContext>));

            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee>), typeof(Repository.GenericRepository<DAL.Employee>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Permission>), typeof(Repository.GenericRepository<DAL.Permission>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Country>), typeof(Repository.GenericRepository<DAL.Country>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Department>), typeof(Repository.GenericRepository<DAL.Department>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Achievement>), typeof(Repository.GenericRepository<DAL.Achievement>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.AssigmentEmployee>), typeof(Repository.GenericRepository<DAL.AssigmentEmployee>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Assignment>), typeof(Repository.GenericRepository<DAL.Assignment>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Attendance>), typeof(Repository.GenericRepository<DAL.Attendance>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Badges_Employee>), typeof(Repository.GenericRepository<DAL.Badges_Employee>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Blog>), typeof(Repository.GenericRepository<DAL.Blog>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.BlogsCategory>), typeof(Repository.GenericRepository<DAL.BlogsCategory>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.BlogsComment>), typeof(Repository.GenericRepository<DAL.BlogsComment>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.BlogsPhoto>), typeof(Repository.GenericRepository<DAL.BlogsPhoto>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.BlogsVideo>), typeof(Repository.GenericRepository<DAL.BlogsVideo>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Bonu>), typeof(Repository.GenericRepository<DAL.Bonu>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Calender>), typeof(Repository.GenericRepository<DAL.Calender>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Commission>), typeof(Repository.GenericRepository<DAL.Commission>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Complaint>), typeof(Repository.GenericRepository<DAL.Complaint>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Contract>), typeof(Repository.GenericRepository<DAL.Contract>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Deduction>), typeof(Repository.GenericRepository<DAL.Deduction>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Department>), typeof(Repository.GenericRepository<DAL.Department>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.EmployeeExit>), typeof(Repository.GenericRepository<DAL.EmployeeExit>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.EmployeeOfTheMonth>), typeof(Repository.GenericRepository<DAL.EmployeeOfTheMonth>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee_Compilaint>), typeof(Repository.GenericRepository<DAL.Employee_Compilaint>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee_Memo>), typeof(Repository.GenericRepository<DAL.Employee_Memo>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee_Project>), typeof(Repository.GenericRepository<DAL.Employee_Project>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee_Termination>), typeof(Repository.GenericRepository<DAL.Employee_Termination>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee_Warning>), typeof(Repository.GenericRepository<DAL.Employee_Warning>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.JobTitle>), typeof(Repository.GenericRepository<DAL.JobTitle>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Loan>), typeof(Repository.GenericRepository<DAL.Loan>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Memo>), typeof(Repository.GenericRepository<DAL.Memo>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.MenuItem>), typeof(Repository.GenericRepository<DAL.MenuItem>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Message>), typeof(Repository.GenericRepository<DAL.Message>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.NewsCategory>), typeof(Repository.GenericRepository<DAL.NewsCategory>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.NewsItem>), typeof(Repository.GenericRepository<DAL.NewsItem>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Notification>), typeof(Repository.GenericRepository<DAL.Notification>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.NotificationsEmployee>), typeof(Repository.GenericRepository<DAL.NotificationsEmployee>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Project>), typeof(Repository.GenericRepository<DAL.Project>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Promotion>), typeof(Repository.GenericRepository<DAL.Promotion>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.RecruitmentCandidate>), typeof(Repository.GenericRepository<DAL.RecruitmentCandidate>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.RecruitmentInterview>), typeof(Repository.GenericRepository<DAL.RecruitmentInterview>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.RecruitmentJob>), typeof(Repository.GenericRepository<DAL.RecruitmentJob>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Resignation>), typeof(Repository.GenericRepository<DAL.Resignation>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Salary>), typeof(Repository.GenericRepository<DAL.Salary>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.SalaryDetail>), typeof(Repository.GenericRepository<DAL.SalaryDetail>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.SalaryItem>), typeof(Repository.GenericRepository<DAL.SalaryItem>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.SalaryPayslip>), typeof(Repository.GenericRepository<DAL.SalaryPayslip>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Station>), typeof(Repository.GenericRepository<DAL.Station>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Termination>), typeof(Repository.GenericRepository<DAL.Termination>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.TimeSheet_Phase>), typeof(Repository.GenericRepository<DAL.TimeSheet_Phase>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.TimeSheet_Record>), typeof(Repository.GenericRepository<DAL.TimeSheet_Record>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Transfeer>), typeof(Repository.GenericRepository<DAL.Transfeer>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Warning>), typeof(Repository.GenericRepository<DAL.Warning>));
            services.AddScoped(typeof(Repository.IGenericRepository<DAL.Employee_JobTitle>), typeof(Repository.GenericRepository<DAL.Employee_JobTitle>));

            // Register Jwt as the Authentication service
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "JwtBearer";
                options.DefaultChallengeScheme = "JwtBearer";
            })
            .AddJwtBearer("JwtBearer", jwtBearerOptions =>
            {
                jwtBearerOptions.TokenValidationParameters =
              new TokenValidationParameters
              {
                  ValidateIssuerSigningKey = true,
                  IssuerSigningKey = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(settings.Key)),
                  ValidateIssuer = true,
                  ValidIssuer = settings.Issuer,

                  ValidateAudience = true,
                  ValidAudience = settings.Audience,

                  ValidateLifetime = true,
                  ClockSkew = TimeSpan.FromMinutes(
                         settings.MinutesToExpiration)
              };
                jwtBearerOptions.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.SecurityToken is JwtSecurityToken accessToken)
                        {
                            var userName = accessToken.Claims.FirstOrDefault(a => a.Type == Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub)?.Value;
                            var email = accessToken.Claims.FirstOrDefault(a => a.Type == "Email")?.Value;
                            context.HttpContext.Items["Id"] = userName;
                            var userInfoToken = context.HttpContext.RequestServices.GetRequiredService<UserInfoToken>();
                            userInfoToken.Id = userName;
                            userInfoToken.Email = email;
                        }
                        return Task.CompletedTask;
                    }
                };
            });





            services.AddAuthorization(); services.AddCors(options =>
            {
                options.AddPolicy("ExposeResponseHeaders",
                    builder =>
                    {
                        builder.WithOrigins("http://localhost:4000",
                                            "http://localhost:4200",
                                             "http://localhost:4201",
                                             "http://localhost:8080",
                                             "https://hr.ApexSolution.net",
                                             "http://hr.ApexSolution.net")
                               .WithExposedHeaders("X-Pagination")
                               .AllowAnyHeader()
                               .AllowCredentials()
                               .WithMethods("POST", "PUT", "PATCH", "GET", "DELETE")
                               .SetIsOriginAllowed(host => true);
                    });
            });

            services.Configure<IISServerOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });
            services.AddResponseCompression(options =>
            {
                options.Providers.Add<GzipCompressionProvider>();
            });
            services.AddControllers()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                });
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "HRMS API"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                   {
                     new OpenApiSecurityScheme
                     {
                       Reference = new OpenApiReference
                       {
                         Type = ReferenceType.SecurityScheme,
                         Id = "Bearer"
                       }
                      },
                      new string[] { }
                    }
                  });
                //Set the comments path for the Swagger JSON and UI.
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });

            SpaStartup.ConfigureServices(services);
        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(appBuilder =>
                {
                    appBuilder.Run(async context =>
                    {
                        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
                        if (exceptionHandlerFeature != null)
                        {
                            var logger = loggerFactory.CreateLogger("Global exception logger");
                            logger.LogError(500,
                                exceptionHandlerFeature.Error,
                                exceptionHandlerFeature.Error.Message);
                        }
                        context.Response.StatusCode = 500;
                        await context.Response.WriteAsync("An unexpected fault happened. Try again later.");
                    });
                });
            }
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });
            app.UseSwaggerUI(c =>
            {
                c.DefaultModelsExpandDepth(-1);
                c.SwaggerEndpoint($"v1/swagger.json", "Chem Website");
                c.RoutePrefix = "swagger";
            });
            app.UseStaticFiles();

            app.UseCors("ExposeResponseHeaders");
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseRouting();
            app.UseAuthorization();
            app.UseResponseCompression();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            SpaStartup.Configure(app);
        }
        public JwtSettings GetJwtSettings()
        {
            JwtSettings settings = new JwtSettings();

            settings.Key = Configuration["JwtSettings:key"];
            settings.Audience = Configuration["JwtSettings:audience"];
            settings.Issuer = Configuration["JwtSettings:issuer"];
            settings.MinutesToExpiration =
             Convert.ToInt32(
                Configuration["JwtSettings:minutesToExpiration"]);

            return settings;
        }
    }
    public class UserInfoToken
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string ConnectionId { get; set; }
    }
}