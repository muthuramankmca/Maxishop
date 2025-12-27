using MaxiShop.Infrastructure;
using MaxiShop.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using MaxiShop.Application;
using MaxiShop.Infrastructure.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructureRegistureService();
builder.Services.AddApplicationService();
  
builder.Services.AddCors(options =>
{
    options.AddPolicy("CustomePolicy", x => x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
    //AllowAnyHeader() - authondication used JWT tockens.
    //AllowAnyMethod() - any type of Method like post,get ,etc..,
});

#region Database Connectivity
builder.Services.AddDbContext<MaxiShopDBContext>(options=> options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), b => b.MigrationsAssembly("MaxiShop.Infrastructure")));
#endregion
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApplicationService();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region configuration of date seeding

static async void UpdateDatabaseAsync(IHost host)
{
    using (var scope = host.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<MaxiShopDBContext>();
            if (context.Database.IsSqlServer())
            {
                context.Database.Migrate();
            }
            await SeedData.SeedDataAsync(context);
        }
        catch (Exception ex)
        {
            var logger=scope.ServiceProvider.GetService<ILogger<Program>>();
            logger.LogError(ex, "An error occured while migrating or seeding the database");
            throw;
        }
    }
}
#endregion


var app = builder.Build();

UpdateDatabaseAsync(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("CustomePolicy");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
