using Microsoft.EntityFrameworkCore;
using recharges_api;
using recharges_api.Endpoints;
using recharges_api.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services
    .AddOpenApi()
    .AddMediatR(opt => opt.RegisterServicesFromAssemblies(typeof(Program).Assembly))
    .AddDbContext<ApplicationContext>(opt => opt.UseInMemoryDatabase("Db"))
    .AddCors(opt => opt.AddPolicy("all", configure => configure.WithOrigins("*").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("all");
app.MapOperatorsEndpoints();
app.MapRechargesEndpoints();

using (var scope = app.Services.CreateScope())
{
    SeedData.Load(scope.ServiceProvider.GetRequiredService<ApplicationContext>());
}
app.Run();

