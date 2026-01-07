using Microsoft.EntityFrameworkCore;
using user_manager_backend.Data;
using user_manager_backend.Repository;
using user_manager_backend.Service;

var builder = WebApplication.CreateBuilder(args);

// Dependency Injection for DbContext.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
// Dependency Injection for User Repository.
builder.Services.AddScoped<IUserRepository, CUserRepository>();
//Dependency Injection for User Service.
builder.Services.AddScoped<IUserService, CUserService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    

}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
