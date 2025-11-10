using Infrastracture;
using Infrastracture.Entities; // Required for User
using Microsoft.EntityFrameworkCore;
using ServiceLayer.Interfaces;
using ServiceLayer.Services.Implementations; // Ensure you have this using statement
using Microsoft.AspNetCore.Identity; 
using ServiceLayer.Services; // Ensure you have this using statement

var builder = WebApplication.CreateBuilder(args);

// --- 1. Database Configuration (Keeping In-Memory for now) ---
builder.Services.AddDbContext<BookSwapContext>(options =>
    options.UseInMemoryDatabase("BookSwapDB"));

// --- 2. Identity Service Registration and Strict Password Policy ---
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    // Configure Strict Password Requirements:
    
    // Setting these ensures that all types of characters are required.
    options.Password.RequireUppercase = true;
    options.Password.RequireDigit = true;        
    options.Password.RequireNonAlphanumeric = true; 
    options.Password.RequireLowercase = true;
    
    // Set a reasonable minimum length.
    options.Password.RequiredLength = 12;

    // User settings
    options.User.RequireUniqueEmail = true;

})
    // Tell Identity to use your BookSwapContext
    .AddEntityFrameworkStores<BookSwapContext>()
    .AddDefaultTokenProviders(); 

// --- 3. Register All Application Services ---
// Register existing services
builder.Services.AddScoped<IBookService, BookService>();
// Register the new services we planned earlier
builder.Services.AddScoped<IUserService, UserService>(); 
builder.Services.AddScoped<ISwapService, SwapService>(); 
builder.Services.AddScoped<IAccountService, AccountService>(); 

// Add MVC controllers and views
builder.Services.AddControllersWithViews();


var app = builder.Build();

// Error handling for production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

// 💡 CRITICAL CHANGE: Identity middleware MUST be here
app.UseAuthentication(); 
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Book}/{action=Index}/{id?}");

app.Run();