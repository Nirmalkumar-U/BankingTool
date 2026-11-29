using AssetManagement.AngularWeb.Controllers;
using BankingTool.Service;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to use development certificate
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5271); // HTTP
    serverOptions.ListenAnyIP(7113, listenOptions =>
    {
        listenOptions.UseHttps(); // Will use the default dev certificate
    });
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IEncriptDecriptService, EncriptDecriptService>();
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowAllOrigins", builder =>
    {
        builder.WithOrigins(
                "https://localhost:55530",
                "http://localhost:55530",
                "https://127.0.0.1:55530",
                "http://127.0.0.1:55530")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var appSettings = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettings);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("AllowAllOrigins");
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("/index.html").RequireCors("AllowAllOrigins");

app.MapFallbackToFile("/index.html");

app.Run();
