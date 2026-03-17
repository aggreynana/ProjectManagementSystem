using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Project_Management_System.Api.Middleware;
using Project_Management_System.Application.Interface;
using Project_Management_System.Application.Service;
using Project_Management_System.Domain.Entities;
using Project_Management_System.Infrastructure.Persistence;
using Project_Management_System.Infrastructure.Repository;
using Project_Management_System.Middleware;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//
// ----------------------------
// Database
// ----------------------------
//

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

//
// ----------------------------
// Repository Layer
// ----------------------------
//

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

//
// ----------------------------
// Service Layer
// ----------------------------
//

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

//
// ----------------------------
// Password Hasher
// ----------------------------
//

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

//
// ----------------------------
// Controllers
// ----------------------------
//

builder.Services.AddControllers();

//
// ----------------------------
// JWT Authentication
// ----------------------------
//

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key missing (Jwt:Key)");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });

//
// ----------------------------
// Authorization
// ----------------------------
//

builder.Services.AddAuthorization();

//
// ----------------------------
// Swagger
// ----------------------------
//

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

//
// ----------------------------
// Middleware Pipeline
// ----------------------------
//

// Global exception middleware
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication MUST come before Authorization
app.UseAuthentication();
app.UseAuthorization();

//
// ----------------------------
// Controller Routing
// ----------------------------
//

app.MapControllers();

app.Run();
