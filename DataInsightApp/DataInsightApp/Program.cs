using DataInsightApp.Data;
using DataInsightApp.Middleware;
using DataInsightApp.Models;
using DataInsightApp.Repositories;
using DataInsightApp.Services;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// ✅ appsettings.json'dan connection string al
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DB
builder.Services.AddDbContext<ConnectionDB>(options =>
    options.UseSqlite(connectionString));

// servisler
builder.Services.AddScoped<ISalesRepository, SalesRepository>();
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<SummaryService>();
builder.Services.AddScoped<OpenAIService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ✅ WAL KAPAT (EN KRİTİK KISIM)

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<ExceptionMiddleware>();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Sale}/{action=Index}/{id?}");

app.Run();