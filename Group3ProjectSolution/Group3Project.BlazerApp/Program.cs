using Group3Project.BlazerApp.Components;
using Group3ProjectSystem.BLL;
using Group3ProjectSystem.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("StarTED");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("The StarTED connection string is missing");

builder.Services.AddDbContextFactory<StarTEDContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ProgramDataService>();
builder.Services.AddScoped<ProgramService>();
// <<<<<<< HEAD
builder.Services.AddScoped<EmployeeDataServices>();
builder.Services.AddScoped<EmployeeServices>();
// =======
builder.Services.AddScoped<PositionService>();
// >>>>>>> c8b7621957581ffad31505c9772cf49c6f966ce8

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
