using PvfCode.Admin.Blazor.Data;
using PvfCodeApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddBootstrapBlazor();
builder.Services.AddAutoMapper(typeof(PvfCodeApi.Services.AutoMapperConfig.AutoMapperConfigs));

builder.Services.AddSingleton<ServiceDesktop>();
builder.Services.AddSingleton<ServiceAccount>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();