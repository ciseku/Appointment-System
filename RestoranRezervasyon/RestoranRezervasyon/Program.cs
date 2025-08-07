using RestoranRezervasyon.Models;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder applicationBuilder = WebApplication.CreateBuilder(args);

var builder = applicationBuilder;
builder.Services.AddDbContext<ReservationDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("ReservationConnection")));


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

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
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
	//name: "default",
	//pattern: "{controller=Home}/{action=Index}/{id?}");
	name: "default",
	pattern: "{controller=Reservation}/{action=Create}/{id?}");

app.Run();
