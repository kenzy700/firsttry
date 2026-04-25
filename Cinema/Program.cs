using Cinema.data;
using Cinema.repo;
using Cinema.repo.irepo;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<dbcontext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
builder.Services.AddScoped<iUserrepo, Userrepo>();
builder.Services.AddScoped<iBookingrepo, Bookingrepo>();
builder.Services.AddScoped<iShowTimerepo, ShowTimerepo>();
builder.Services.AddScoped<iMoviesrepo, Moviesrepo>();
builder.Services.AddScoped<iHallrepo, Hallrepo>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
