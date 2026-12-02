
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Services;
using PersonalBudgetingAndFinanceApp.Models.Entities;

// Create the web application builder.
var builder = WebApplication.CreateBuilder(args);

// Configure the SQLite database connection.
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"))
);

// Configure ASP.NET Core Identity for user authentication.
builder.Services.AddDefaultIdentity<User>(
    options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Register MVC controllers and views.
builder.Services.AddControllersWithViews();

// Register Razor Pages for Identity.
builder.Services.AddRazorPages();
// Configure antiforgery protection for REST API requests.
// Clients send the request token using the specified header.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});
// Configure Identity cookie authentication responses.
// API requests receive HTTP status codes instead of
// redirects to HTML login or access-denied pages.
builder.Services.ConfigureApplicationCookie(options =>
{
    // Handle requests from unauthenticated users.
    options.Events.OnRedirectToLogin = context =>
    {
        // Return HTTP 401 for REST API requests.
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            return Task.CompletedTask;
        }

        // Preserve normal MVC login redirects.
        context.Response.Redirect(context.RedirectUri);

        return Task.CompletedTask;
    };

    // Handle requests from users without sufficient permission.
    options.Events.OnRedirectToAccessDenied = context =>
    {
        // Return HTTP 403 for REST API requests.
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            return Task.CompletedTask;
        }

        // Preserve normal MVC access-denied redirects.
        context.Response.Redirect(context.RedirectUri);

        return Task.CompletedTask;
    };
});

// Register the existing application repositories.
builder.Services.AddScoped<IUserRepository, DbUserRepository>();
builder.Services.AddScoped<IExpenseRepository, DbExpenseRespository>();
builder.Services.AddScoped<IBudgetRepository, DbBudgetRepository>();
builder.Services.AddScoped<IBudgetCategoryRepository, DbBudgetCategoryRepository>();
builder.Services.AddScoped<ICategoryRepository, DbCategoryRespository>();
builder.Services.AddScoped<IIncomeRepository, IncomeRepository>();

// Register the savings goal repository.
// This allows SavingsGoalController to receive the repository
// through dependency injection.
builder.Services.AddScoped<ISavingsGoalRepository, DbSavingsGoalRepository>();

// Savings contribution repository registration can be enabled
// when its implementation is completed.
// builder.Services.AddScoped<ISavingsContributionRepository, DbSavingsContributionRepository>();

// Register the savings progress calculation service.
// Scoped creates one service instance per HTTP request.
builder.Services.AddScoped<
    ISavingsProgressService,
    SavingsProgressService>();

// Register the spending summary reporting service.
// A new service instance is created for each HTTP request.
builder.Services.AddScoped<
    ISpendingSummaryService,
    SpendingSummaryService>();

builder.Services.AddScoped<SpendingInsightsService>();


// Build the web application.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // Display the application error page in production.
    app.UseExceptionHandler("/Home/Error");

    // Enable HTTP Strict Transport Security.
    app.UseHsts();
}

// Preserve the project's existing HTTPS configuration.
// app.UseHttpsRedirection();

// Enable application routing.
app.UseRouting();

// Identify the currently logged-in user.
app.UseAuthentication();

// Check whether the user has permission to access a resource.
app.UseAuthorization();

// Map attribute-routed REST API controllers.
app.MapControllers();

// Configure static assets such as CSS and JavaScript.
app.MapStaticAssets();

// Configure the default MVC controller route.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Enable Razor Pages, including Identity pages.
app.MapRazorPages();

// Start the application.
app.Run();
