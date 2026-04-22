using Microsoft.EntityFrameworkCore;
using StudentMangement.Models;
using StudentMangement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Data base connection

builder.Services.AddDbContext<DatabaseConnection>(
    x=> x.UseSqlServer(builder.Configuration.GetConnectionString("myconnection"))
    );

// Adding Session

builder.Services.AddSession(
    x=> x.IdleTimeout=TimeSpan.FromMinutes(10)
    );


// Email 

builder.Services.AddScoped<EmailSender>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

// Session enable

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Website}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
