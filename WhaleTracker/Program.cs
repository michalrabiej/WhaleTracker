using Hangfire;
using WhaleTracker.Application;
using WhaleTracker.Infrastructure;
using WhaleTracker.Infrastructure.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddApplicationConfiguration();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    DashboardTitle = "Whale Tracker - Background Jobs"
});

app.MapControllers();

RecurringJob.AddOrUpdate<MonitoringBackgroundJob>(
    "monitor-institutions",
    job => job.ExecuteAsync(CancellationToken.None),
    Cron.Hourly,
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.Local,
    }
);

app.Run();
