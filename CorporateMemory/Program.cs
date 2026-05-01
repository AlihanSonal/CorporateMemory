using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Infrastucture.Data;
using CorporateMemory.Infrastucture.Services;
using CorporateMemory.Infrastucture.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using CorporateMemory.API.ApiLayerExtensions;
using CorporateMemory.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactAppPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // React'in adresi (Sonunda '/' olmasın!)
              .AllowAnyHeader()  // Token vb. her şeye izin ver
              .AllowAnyMethod()  // GET, POST, PUT her şeye izin ver
              .AllowCredentials(); // Güvenlik kimliklerine izin ver
    });
});

builder.Services.LoadAPILayerExtensions();
builder.Services.LoadInfrastructureLayerExtensions(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("ReactAppPolicy");
app.UseMiddleware<TenantMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
