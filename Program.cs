using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatformService.Profiles;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDbContext<AppDbContext>(opts => opts.UseInMemoryDatabase("InMem"));
builder.Services.AddControllers();
builder.Services.AddAutoMapper(config => config.AddProfile(typeof(PlatformsProfile)));
builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app. UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseEndpoints(endpoints => endpoints.MapControllers());

PrepDb.PrepPopulation(app);

app.Run();
