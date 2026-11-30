using Scalar.AspNetCore;
using RoyalVilla_API.Data;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Models;
using RoyalVilla_API.Models.DTO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
    option.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<VillaCreateDTO,Villa>();
    o.CreateMap<VillaUpdateDTO, Villa>()
     .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
    o.CreateMap<VillaDTO, Villa>();
});
var app = builder.Build();
await SeedDataAsync(app);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//for automaticaly migrate newly craeted/updated
static async Task SeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();
}

