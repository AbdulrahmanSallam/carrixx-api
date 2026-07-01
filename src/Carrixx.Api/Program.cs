using Carrixx.Application;

var builder = WebApplication.CreateBuilder(args);

{
    builder.Services.AddOpenApi();
    builder.Services.AddControllers();

    // layers
    builder.Services.AddApplication().AddInfrastructure();


}

var app = builder.Build();

{
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.MapControllers();
}

app.Run();
