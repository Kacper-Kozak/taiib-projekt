using BLL;
using DAL;
using IBLL;
using IDAL;
using Microsoft.EntityFrameworkCore;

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

builder.Services.AddScoped<IUzytkownicyWSerwisie, UzytkownicyWSerwisie>();
builder.Services.AddScoped<IWiadomosciWSerwisie, WiadomosciWSerwisie>();
builder.Services.AddScoped<IZarzadzanieSprzetem, ZarzadzanieSprzetem>();
builder.Services.AddScoped<IZarzadzanieZamowieniami, ZarzadzanieZamowieniami>();
builder.Services.AddScoped<IZarzadzanieZasobami, ZarzadzanieZasobami>();
builder.Services.AddScoped<IZarzadzanieZleceniami, ZarzadzanieZleceniami>();


builder.Services.AddCors(corsBuilder => corsBuilder.AddPolicy("PolitykaCORS", policyBuilder =>
                        policyBuilder.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod().Build()));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseCors("PolitykaCORS");

app.UseAuthorization();

app.MapControllers();

app.Run();