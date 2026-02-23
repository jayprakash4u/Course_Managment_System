using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.Data;
using Online_Course_Managment_System_Api.Mapper;
using Online_Course_Managment_System_Api.Repositories.Implementations;
using Online_Course_Managment_System_Api.Repositories.Interfaces;
using Online_Course_Managment_System_Api.Services.Implementations;
using Online_Course_Managment_System_Api.Services.Interfaces;
using Online_Course_Managment_System_Api.Validators;
using Online_Course_Managment_System_Api.DTOs.Users;
using Online_Course_Managment_System_Api.DTOs.Courses;
using Online_Course_Managment_System_Api.DTOs.Modules;
using Online_Course_Managment_System_Api.DTOs.Lessons;
using Online_Course_Managment_System_Api.DTOs.Enrollments;
using FluentValidation;
using FluentValidation.AspNetCore;
using Online_Course_Managment_System_Api.Helpers;
using Online_Course_Managment_System_Api.Middleware;
using Online_Course_Managment_System_Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
);

//==================Repositories=================================
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();

//======================Services=========================
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<IModuleService, ModuleService>();
builder.Services.AddScoped<ICourseService, CourseService>();

//=======================JwtHelper=======================
builder.Services.AddScoped<JwtHelper>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// FluentValidation - Register all validators
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

builder.Services.AddControllers();

// Response Caching

//=======================JWT Authentication=======================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swagger configuration
builder.Services.AddSwaggerGen();

// Rate Limiting
builder.Services.AddCustomRateLimiting(builder.Configuration);

// Response Caching
builder.Services.AddResponseCaching();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCorrelationId();
// Temporarily disabled due to stream issues
// app.UseMiddleware<RequestResponseLoggingMiddleware>();
// app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionalHandlingMiddleware>();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseResponseCaching();

app.MapControllers();

app.Run();
