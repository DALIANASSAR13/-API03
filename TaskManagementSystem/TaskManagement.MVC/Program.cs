
using TaskManagement.MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Register HTTP Client
builder.Services.AddHttpClient<ITaskApiService, TaskApiService>(
    client =>
    {
        var baseUrl = builder.Configuration["ApiSettings:BaseUrl"]
            ?? throw new InvalidOperationException(
                "API Base URL is missing.");

        client.BaseAddress = new Uri(baseUrl);
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tasks}/{action=Index}/{id?}");
app.Run();
