using BusinessLogicLayer.Interface;
using BusinessLogicLayer.JwtService;
using BusinessLogicLayer.Mapping;
using BusinessLogicLayer.Password;
using BusinessLogicLayer.RabbitMQService;
using BusinessLogicLayer.RabbitMQService.BusinessLogicLayer.RabbitMQService;
using BusinessLogicLayer.Service;
using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using Data_Access_Layer.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ModelLayer;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add DB context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Model Mapper
builder.Services.AddAutoMapper(typeof(UserMapping));
builder.Services.AddAutoMapper(typeof(NoteMapping));

// Add password service
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IRabbitMQProducer, RabbitMQProducer>();

// Option 2: Using only the class
// Correct way to register a BackgroundService
builder.Services.AddHostedService<RabbitMQConsumer>();


// Add UserRepository service
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<ILabelRepository, LabelRepository>();
builder.Services.AddScoped<ICollaboratorRepository, CollaboratorRepository>();

// Add UserService 
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<INotesService , NoteService>();
builder.Services.AddScoped<ICollaboratorService, CollaboratorService>();
builder.Services.AddScoped<ILabelService, LabelService>();

// Add Jwt Service

builder.Services.AddScoped<IJwtService , JwtService>();
builder.Services.AddScoped<IMailService, MailService>();


// JWT Authentication (keep your existing config)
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
            ValidAudience = builder.Configuration["Jwt:Audience"], // Fix case: "jwt" ? "Jwt"
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)) // Fix case: "key" ? "Key"
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// SINGLE SwaggerGen configuration with auth
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379"; // or your connection string
    options.InstanceName = "MyApp_";
});

var app = builder.Build();

// CORRECT middleware order
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();  // REQUIRED: Add this
app.UseAuthorization();

app.MapControllers();

app.Run();

