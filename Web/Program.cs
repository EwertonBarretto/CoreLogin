using Application;
using ApplicationService.Interfaces;
using Domain.Interfaces.Repository;
using Domain.Interfaces.Services;
using Infra.CrossCutting;
using Infra.Data.Context;
using Infra.Data.Repository;
using Microsoft.EntityFrameworkCore;
using Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddServices(builder.Configuration);

//var connectionString = builder.Configuration.GetConnectionString("DefaultConection");

//builder.Services.AddDbContext<MySqlDbContext>(options =>
//{
//    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
//});

//// INTERFACE E REPOSITORIO
//builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
//builder.Services.AddScoped<IUserRepository, UserRepository>();

////Services
//builder.Services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));

//// APPLICATION SERVICE
//builder.Services.AddScoped(typeof(IAppServiceBase<>), typeof(AppServiceBase<>));
//builder.Services.AddScoped<IUserAppService, UserAppService>();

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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
