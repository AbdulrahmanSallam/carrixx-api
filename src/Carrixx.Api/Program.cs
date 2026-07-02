using Carrixx.Application;
using Carrixx.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

{
    builder.Services.AddControllers();

    // layers - pass configuration to AddInfrastructure
    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration);
}

var app = builder.Build();

{
    if (app.Environment.IsDevelopment())
    {
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
}

app.Run();