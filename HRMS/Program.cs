using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using HRMS;
using HRMS.Controllers;
using DAL;
using System.Configuration;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Humanizer.Configuration;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddDbContextPool<HRMSContext>(
    o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Add Hangfire services.
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

// Add the processing server as IHostedService
builder.Services.AddHangfireServer();

var app = builder.Build();

ILoggerFactory loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
startup.Configure(app, app.Environment, loggerFactory);


app.UseHangfireDashboard();
app.UseEndpoints(endpoints =>
{
    endpoints.MapHangfireDashboard();
});

app.Run();