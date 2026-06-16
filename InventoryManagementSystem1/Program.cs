using InventoryManagementSystem1.Data;
using InventoryManagementSystem1.Repositories;
using InventoryManagementSystem1.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"), sqlServerOptionsAction: sqlOptions =>
        {
            // Increases the timeout from 30 seconds to 120 seconds (2 minutes)
            sqlOptions.CommandTimeout(120);
        }));

// MVC
builder.Services.AddControllersWithViews();

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Session backing store
builder.Services.AddDistributedMemoryCache();

builder.Services.AddHttpContextAccessor();

// Dependency Injection
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<ProductService>();

builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<CustomerService>();

builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<CategoryService>();

//builder.Services.AddScoped<CustomerProductRepository>();
//builder.Services.AddScoped<CustomerProductService>();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Database Initialization on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.EnsureCreatedAsync();
}

// Configure middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session must be placed before Authorization
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

// MVC route defaulting to Account Controller
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}")
    .WithStaticAssets();

// API attribute routing
app.MapControllers();

app.Run();
