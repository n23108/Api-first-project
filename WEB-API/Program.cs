using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repositories;
using services;
using Services;
using WEB_API;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IUsersService, UsersService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordsService, PasswordsService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoriesRepository, CategoriesRepository>();
builder.Services.AddScoped<ICategoriesService, CategoriesService>();
builder.Services.AddScoped<IOrdersService, OrdersService>();
builder.Services.AddScoped<IOrdersRepository, OrdersRepository>();
builder.Services.AddScoped<IOrderItemsRepository, OrderItemsRepository>();
builder.Services.AddScoped<IOrderItemsService, OrderItemsService>();
builder.Services.AddTransient<IOrderTotalCalculator, OrderTotalCalculator>();
builder.Services.AddTransient<IRatingDL, RatingDL>();
builder.Services.AddTransient<IRatingBL, RatingBL>();

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddDbContext<ManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("home")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Host.UseNLog();
builder.Services.AddAutoMapper(typeof(WEB_API.Mapper).Assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Logger.LogInformation("Starting WEB-API in {Environment} environment", app.Environment.EnvironmentName);

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseFileServer();
app.Map("/api",app2=>
{
    app2.UseErrorHandlingMiddleware();
    app2.UseRouting();
    app2.UseMiddleware<Middleware>();
    app2.UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();
    });
});

app.UseAuthorization();

app.MapControllers();
app.Run();
