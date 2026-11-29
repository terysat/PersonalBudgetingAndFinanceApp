using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Services;
using PersonalBudgetingAndFinanceApp.Models.Entities;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>
    (options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<IUserRepository, DbUserRepository>();
builder.Services.AddScoped<IExpenseRepository, DbExpenseRespository>();
builder.Services.AddScoped<IBudgetRepository, DbBudgetRepository>();
builder.Services.AddScoped<IBudgetCategoryRepository, DbBudgetCategoryRepository>();
builder.Services.AddScoped<ICategoryRepository, DbCategoryRespository>();
// builder.Services.AddScoped<IIncomeRepository, DbIncomeRespository>();
// builder.Services.AddScoped<ISavingsContributionRepository, DbSavingsContributionRepository>();
// builder.Services.AddScoped<ISavingsGoalRepository, DbSavingsGoalRespository>();
builder.Services.AddScoped<IIncomeRepository, IncomeRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseRouting();

// Identify the logged-in user
app.UseAuthentication();

// Check whether the user is authorized
app.UseAuthorization();

app.MapStaticAssets();

// Map attribute-routed REST API controllers
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
    
    app.MapRazorPages();


app.Run();
