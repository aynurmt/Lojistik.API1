using Microsoft.EntityFrameworkCore;
using Lojistik.API1.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsýný Ekle
builder.Services.AddDbContext<LojistikContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CORS Ayarý (Web projesinin API'ye ulaþabilmesi için þart)
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Swagger Ayarlarý
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 4. CORS'u kullanýma aç
app.UseCors();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();