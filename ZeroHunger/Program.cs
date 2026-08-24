using System.Text;
using BLL.Profiles;
using BLL.Services;
using DAL.EF;
using DAL.EF.Tables;
using DAL.Repos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<AdminRepo>();
builder.Services.AddScoped<RestaurantRepo>();
builder.Services.AddScoped<CollectionRequestRepo>();
builder.Services.AddScoped<DistributionRepo>();
builder.Services.AddScoped<EmployeeRepo>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RestaurantService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<CollectionRequestService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddDbContext<ZeroHungerDbContext>(opt => {
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConn"));
});

var jwtKey = "ZeroHungerSecretKeyMustBeAtLeast32Chars!!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "ZeroHunger",
            ValidAudience = "ZeroHungerUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ZeroHungerDbContext>();
    if (!db.Admins.Any())
    {
        db.Admins.Add(new Admin
        {
            Name = "NGO Admin",
            Email = "admin@zerohunger.org",
            PasswordHash = "Admin@123"
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
