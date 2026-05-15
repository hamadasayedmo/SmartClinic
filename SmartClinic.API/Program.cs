using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartClinic.API.Middlewares;
using SmartClinic.Application.Common.Authorization;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.Appointment;
using SmartClinic.Application.Interfaces.Services.Doctor;
using SmartClinic.Application.Interfaces.Services.MedicalRecord;
using SmartClinic.Application.Interfaces.Services.Patient;
using SmartClinic.Application.Interfaces.Services.Prescription;
using SmartClinic.Application.Interfaces.Services.UserAuth;
using SmartClinic.Application.Mapping;
using SmartClinic.Application.Services;
using SmartClinic.Application.Services.Appointment;
using SmartClinic.Application.Services.MedicalRecord;
using SmartClinic.Application.Services.Patient;
using SmartClinic.Application.Services.Prescription;
using SmartClinic.Application.Services.UserAuth;
using SmartClinic.Application.Validators.Patient;
using SmartClinic.Domain.Enums;
using SmartClinic.Infrastructure.Data;
using SmartClinic.Infrastructure.Repositories;
using SmartClinic.Infrastructure.Repositories.Base;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

#region DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
#endregion

#region Repositories
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(BaseRepository<,>));
#endregion

#region Unit Of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
#endregion

#region Services
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpContextAccessor();
#endregion

#region AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
#endregion

#region Controllers + FluentValidation
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();
#endregion

#region JWT Authentication + Authorization

var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services
    .AddAuthentication(options =>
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
                Encoding.UTF8.GetBytes(jwtKey!)),

            RoleClaimType = ClaimTypes.Role
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();

                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                var response = new ApiResponse<string>
                {
                    Success = false,
                    Message = AuthorizationMessageBuilder.Unauthorized(),
                    Data = null
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response)
                );
            },

            OnForbidden = async context =>
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "application/json";

                var role = context.HttpContext.User
                    .FindFirst(ClaimTypes.Role)?.Value;

                var action = AuthorizationActionResolver.GetAction(context.HttpContext);
                var resource = AuthorizationResourceResolver.GetResource(context.HttpContext);

                string message;

                switch (role)
                {
                    case nameof(UserRole.Doctor):
                        message = AuthorizationMessageBuilder.Forbidden(
                            UserRole.Doctor, action, resource);
                        break;

                    case nameof(UserRole.Receptionist):
                        message = AuthorizationMessageBuilder.Forbidden(
                            UserRole.Receptionist, action, resource);
                        break;

                    case nameof(UserRole.Patient):
                        message = AuthorizationMessageBuilder.Forbidden(
                            UserRole.Patient, action, resource);
                        break;

                    default:
                        message = AuthorizationMessageBuilder.AccessDenied();
                        break;
                }

                var response = new ApiResponse<string>
                {
                    Success = false,
                    Message = message,
                    Data = null
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response)
                );
            }
        };
    });

builder.Services.AddAuthorization();

#endregion

#region Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Smart Clinic Management System",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});
#endregion

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();