using EventEaseSystem.Configuration;
using EventEaseSystem.Data;
using EventEaseSystem.Middleware;
using EventEaseSystem.Models;
using EventEaseSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization;
using EventEaseSystem.Data.Repositories;
using EventEaseSystem.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

builder.Services.AddDatabaseConfiguration(builder.Configuration);

builder.Services.AddScoped<IEventService, EventService>();

builder.Services.AddScoped<IVenueService, VenueService>();

builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddScoped<ICalendarService, CalendarService>();

builder.Services.AddScoped<ISearchService, SearchService>();

builder.Services.AddScoped<IEventTypeService, EventTypeService>(); 

builder.Services.AddScoped<IEventRepository, EventRepository>();

builder.Services.AddScoped<IVenueRepository, VenueRepository>();

builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddScoped<IEventTypeRepository, EventTypeRepository>(); 

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddSingleton(typeof(IConverter), new 
    SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IPdfService, PdfService>();

builder.Services.Configure<AzureBlobStorageSettings>(builder.Configuration.GetSection("AzureBlobStorage"));

builder.Services.AddScoped<AzureBlobStorageService>();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.Configure<PaymentSettings>(builder.Configuration.GetSection("PaymentSettings"));

builder.Services.Configure<CalendarSettings>(builder.Configuration.GetSection("CalendarSettings"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseMiddleware<RateLimitingMiddleware>();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.UseExceptionHandlingMiddleware();

app.UseDatabaseConfiguration();

await RoleConfiguration.ConfigureRoles(app.Services);

await RoleConfiguration.ConfigureServicesAsync(builder.Services, app.Services);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
        await ApplicationDbContextSeed.InitializeAsync(context, services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.Run();