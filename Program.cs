using DriveAPI.BussinesServices;
using DriveAPI.DataServices;
using DriveAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var contentRoot = Directory.GetCurrentDirectory();
var wwwrootPath = Path.Combine(contentRoot, "wwwroot");
Directory.CreateDirectory(wwwrootPath);
var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// DB parameters
var dbName = new ConfigurationBuilder()
    .AddJsonFile("appsettings.Development.json")
    .Build()
    .GetSection("UserDB")["DBName"];
var user = new ConfigurationBuilder()
    .AddJsonFile("appsettings.Development.json")
    .Build()
    .GetSection("UserDB")["user"];
var password = new ConfigurationBuilder()
    .AddJsonFile("appsettings.Development.json")
    .Build()
    .GetSection("UserDB")["password"];
var connectionString =
    "server=localhost; port=3306; database=" + dbName + "; user=" + user + "; password=" + password;

// Add services to the container.
builder.Services.AddTransient<IFileDS, FileDS>();
builder.Services.AddTransient<IFileBS, FileBS>();
builder.Services.AddTransient<IFileStorageDS, FileStorageDS>();
builder.Services.AddTransient<IFileStorageBS, FileStorageBS>();
builder.Services.AddHttpContextAccessor();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
    );
});

builder.Services.AddControllers();

builder.Services.AddDbContext<GeneralContext>(dbContextOptions =>
    dbContextOptions.UseMySQL(connectionString).EnableSensitiveDataLogging().EnableDetailedErrors()
);

//-- Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "PhysioBoard API", Version = "v1" });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = [],
    });
});

//-- AutoMapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();
