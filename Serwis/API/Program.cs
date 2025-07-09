using System.Text;
using API.Handlers;
using BLL;
using DAL;
using IBLL;
using IDAL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DbSerwis>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<ISprzetRepository, SprzetRepository>();
builder.Services.AddScoped<IUzytkownikRepository, UzytkownikRepository>();
builder.Services.AddScoped<IWiadomoscRepository, WiadomoscRepository>();
builder.Services.AddScoped<IZamowienieRepository, ZamowienieRepository>();
builder.Services.AddScoped<IZasobRepository, ZasobRepository>();
builder.Services.AddScoped<IZlecenieRepository, ZlecenieRepository>();

builder.Services.AddScoped<IUzytkownicyService, UzytkownicyService>();
builder.Services.AddScoped<IWiadomosciService, WiadomosciService>();
builder.Services.AddScoped<ISprzetService, SprzetService>();
builder.Services.AddScoped<IZamowieniaService, ZamowieniaService>();
builder.Services.AddScoped<IZasobyService, ZasobyService>();
builder.Services.AddScoped<IZleceniaService, ZleceniaService>();


builder.Services.AddCors(corsBuilder => corsBuilder.AddPolicy("PolitykaCORS", policyBuilder =>
                        policyBuilder.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod().Build()));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<AppExceptionHandler>();

var jwtSettings = builder.Configuration.GetSection("JWT");
var signingKey = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(jwtOptions =>
{
    jwtOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(signingKey)
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseCors("PolitykaCORS");

app.UseAuthentication();
app.UseAuthorization();

app.UseExceptionHandler(_ => { });

app.MapControllers();

app.Run();