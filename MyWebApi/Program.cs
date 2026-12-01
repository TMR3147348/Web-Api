using Microsoft.EntityFrameworkCore;
using MyWebApi.Models;
using Repository;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


//Who registers ICategoryService, IOrderService, IProductService and the repository interfaces? The assignment asks each interface a constructor takes to be registered with AddScoped, AddTransient or AddSingleton
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserService, UserService>();

builder.Services.AddDbContext<JewlaryShopContext>(option =>
option.UseSqlServer(builder.Configuration.GetConnectionString("School")),ServiceLifetime.Transient);

var app = builder.Build();
// Configure the HTTP request pipeline.

builder.Services.AddOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}


app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
