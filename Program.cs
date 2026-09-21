using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.Data.Seed;
using PhongKhamDaKhoa.Services;

var builder = WebApplication.CreateBuilder(args);

// =========================================================
// DATABASE
// =========================================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================================================
// SERVICES
// =========================================================

builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<AdminStatisticsService>();
builder.Services.AddScoped<AdminAccountService>();
builder.Services.AddScoped<AdminConfigurationService>();
builder.Services.AddScoped<CheckInService>();
builder.Services.AddScoped<KhungGioService>();
builder.Services.AddScoped<DoctorService>();


// =========================================================
// SESSION
// =========================================================

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
});

// =========================================================
// MVC + API
// =========================================================

builder.Services.AddControllersWithViews();

// =========================================================
// SWAGGER
// =========================================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// =========================================================
// SWAGGER
// =========================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// =========================================================
// SEED DATABASE
// =========================================================

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    DbInitializer.Seed(context);
    DbInitializer.TaoLaiKhungGioVaLichHenThang7Thang9(context, soBacSiDung: 5);


}

// =========================================================
// HTTP REQUEST PIPELINE
// =========================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// =========================================================
// API CONTROLLERS
// =========================================================

app.MapControllers();

// =========================================================
// MVC CONTROLLERS
// =========================================================

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();