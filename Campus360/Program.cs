using Campus360.Data;
using Campus360.Repositories;
using Campus360.Repositories.Interfaces;
using Campus360.Services;
using Campus360.Services.Interfaces;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
var conncectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Default Connection not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(conncectionString));

builder.Services.AddScoped<IDepartmentRepository,DepartmentRepository>();

builder.Services.AddScoped<IStudentRepository, StudentRepository>();

builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddScoped<IDepartmentService,DepartmentService>();

builder.Services.AddScoped<INoticeRepository, NoticeRepository>();

builder.Services.AddScoped<INoticeService, NoticeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
