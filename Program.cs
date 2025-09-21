using BulkUploadAndExportWithHelpOfExcell.Services;
using OfficeOpenXml;

var builder = WebApplication.CreateBuilder(args);
// Set EPPlus license globally (EPPlus 8+)
//ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
ExcelPackage.License.SetNonCommercialPersonal("Your Name");
// Add services to the container.
builder.Services.AddControllersWithViews();

// Enable session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// Register ClientDAL so it can be injected into controllers
builder.Services.AddScoped<ClientDAL>();
builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<BulkUploadService>();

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
app.UseSession();          // <-- IMPORTANT: enable session middleware BEFORE endpoints
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
