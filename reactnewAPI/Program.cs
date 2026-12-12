using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Controllers.Project04;
using reactnewAPI.Controllers.Project05;
using reactnewAPI.Data;
using Scalar.AspNetCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//{
//    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
//});
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//{
//    options.UseNpgsql(builder.Configuration.GetConnectionString("Local"));
//});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Neon"));
});


builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
{
    options.User.RequireUniqueEmail = true;

})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddCors();
builder.Services.AddScoped<Project04Service>();
builder.Services.AddScoped<Project05PaymentService>();

StripeConfiguration.ApiKey =
    builder.Configuration["Stripe:SecretKey"];
var app = builder.Build();
app.UseCors(opt =>
{
    opt.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
    .WithOrigins("http://localhost:5173")
    .WithOrigins("https://reactnew-portfolio.vercel.app")
    
    ;
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization(); 

app.MapControllers();
app.MapGroup("api").MapIdentityApi<IdentityUser>();

await DbInitializer.InitDb(app);
app.Run();
