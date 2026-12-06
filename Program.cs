/*
======================================================
ZERO LEVEL MINIMAL API DEMO
TOPICS:
1. What is Minimal API
2. What is Microservice
3. What is JWT and how it works
4. What is CORS and when to use it

NO ROLE BASE AUTHORIZATION
VERY SIMPLE + TEACHING FRIENDLY
======================================================
*/

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Zero Level Minimal API",
        Version = "v1",
        Description = "Teaching Minimal API, JWT, CORS for beginners"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer <token>"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] {}
        }
    });
});

// JWT Key
// Never hardcode a signing key. Read it from configuration (user-secrets locally,
// an environment variable such as Jwt__Key in production).
// If none is set, a random demo key is made at startup, so tokens stop working
// after the app restarts. That is fine for learning, not for real apps.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "ZeroLevelAPI",
        ValidateAudience = true,
        ValidAudience = "ZeroLevelClient",
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

////CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowFrontend", policy =>
//    {
//        policy.WithOrigins(
//                "http://localhost:4200",     // Angular
//                "http://localhost:3000",     // React
//                "https://admin.myapp.com"    // Production Admin
//            )
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// Public API
app.MapGet("/",(ClaimsPrincipal user) => "Welcome! This is a public API.").RequireAuthorization();

// Microservice example
app.MapGet("/sum/{a:int}/{b:int}", (int a, int b) =>
{
    return $"Sum of {a} + {b} = {a + b}";
});
// Login API
app.MapPost("/login", (string username, string password) =>
{
    if (username != "student" || password != "1234")
        return Results.Unauthorized();

    var claims = new[]
    {
        new Claim(ClaimTypes.Name, username)
    };

    var token = new JwtSecurityToken(
        issuer: "ZeroLevelAPI",
        audience: "ZeroLevelClient",
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(20),
        signingCredentials: new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            SecurityAlgorithms.HmacSha256)
    );

    return Results.Ok(new
    {
        message = "Login successful. Token generated.",
        token = new JwtSecurityTokenHandler().WriteToken(token)
    });
});

// Secure API
app.MapGet("/profile", (ClaimsPrincipal user) =>
{
    return new
    {
        UserName = user.Identity?.Name,
        Message = "This data is protected by JWT token"
    };
}).RequireAuthorization();

app.Run();