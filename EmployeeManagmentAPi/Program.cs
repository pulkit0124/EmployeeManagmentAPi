using EmployeeManagmentAPi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<EmployeeManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("default")));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMVC", policy =>
    {
        policy.WithOrigins("https://localhost:7106") // your MVC app port
              .AllowAnyHeader()
              .AllowAnyMethod();
    }
  );
 }
);

//  Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "https://localhost:7202",
            ValidAudience = "https://localhost:7202",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("UpadproSector62NoidaSuperKey1234"))
        };
    }
);

//  Add Authorization
builder.Services.AddAuthorization();

//  Swagger/OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Enable Authentication & Authorization Middleware
app.UseAuthentication(); // must come BEFORE
app.UseAuthorization();


app.MapControllers();
app.UseDeveloperExceptionPage();
app.UseCors("AllowMVC");
app.Run();