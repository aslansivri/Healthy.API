
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;
using Healthy.DALL.Concrete;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUyeRepository, UyeRepository>();
builder.Services.AddScoped<IUrunRepository, UrunRepository>();
builder.Services.AddDbContext<HealthyContext>();
builder.Services.AddScoped<IKategoriRepository, KategoriRepository>();
builder.Services.AddScoped<IUreticiRepository, UreticiRepository>();
builder.Services.AddScoped<IIcerikRepository, IcerikRepository>();
builder.Services.AddScoped<IFavoriRepository, FavoriRepository>();
builder.Services.AddScoped<IKaraListeRepository, KaraListeRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
