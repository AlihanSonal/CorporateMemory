using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Infrastucture.Data;
using CorporateMemory.Infrastucture.Repositories;
using CorporateMemory.Infrastucture.Services;
using CorporateMemory.Worker;
using CorporateMemory.Worker.Consumers;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

var builder = Host.CreateApplicationBuilder(args);


// 1. Kasa (TenantService) - Worker'da Scoped olarak ayarlanması önemlidir.
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();

// 2. Veritabanı ve Repository bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
    o => o.UseVector()));

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<ITaskVectorRepository,TaskVectorRepository >();

builder.Services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();
builder.Services.AddScoped<ITaskService,TaskService >();

// 3. AI Servisleri (Ollama Vektör Modeli)
#pragma warning disable SKEXP0001
builder.Services.AddKernel().AddOpenAITextEmbeddingGeneration(
    modelId: "nomic-embed-text",
    apiKey: "ignore-this",
   httpClient: new HttpClient { BaseAddress = new Uri("http://localhost:11434/v1") }
);
#pragma warning restore SKEXP0001

// 4. MassTransit ve RabbitMQ Tüketici Ayarları
builder.Services.AddMassTransit(x =>
{
    // 1. TÜKETİCİLERİ TANITIYORUZ (İkisi de burada olmalı)
    x.AddConsumer<DocumentUploadedEventConsumer>();
    x.AddConsumer<TaskCreatedEventConsumer>(); 

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });

        // 2. MEVCUT KUYRUK (Dokümanlar için)
        cfg.ReceiveEndpoint("document-upload-queue", e =>
        {
            e.ConfigureConsumer<DocumentUploadedEventConsumer>(context);
        });

        // 3. 🔥 YENİ KUYRUK (Task'lar için)
        // RabbitMQ'da "task-created-queue" adında yepyeni bir kuyruk açacak.
        cfg.ReceiveEndpoint("task-created-queue", e =>
        {
            e.ConfigureConsumer<TaskCreatedEventConsumer>(context);
        });
    });
});


var host = builder.Build();
host.Run();
