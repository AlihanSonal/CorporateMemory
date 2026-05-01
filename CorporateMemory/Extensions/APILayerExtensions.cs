using CorporateMemory.Infrastucture.Data;
using MassTransit;
using Microsoft.SemanticKernel;

namespace CorporateMemory.API.ApiLayerExtensions
{
    public static class APILayerExtensions
    {
        public static IServiceCollection LoadAPILayerExtensions(this IServiceCollection services)
        {
#pragma warning disable SKEXP0070 // Ollama paketi ön sürüm olduğu için uyarıyı gizliyoruz
            services.AddOllamaTextEmbeddingGeneration(
                modelId: "nomic-embed-text",
                endpoint: new Uri("http://localhost:11434"));
#pragma warning restore SKEXP0070

#pragma warning disable SKEXP0070
            services.AddOllamaChatCompletion(
                modelId: "llama3",
                endpoint: new Uri("http://localhost:11434"));
#pragma warning restore SKEXP0070

            services.AddMassTransit(x =>
            {
                // API sadece mesaj üreteceği (Publish) için Consumer tanımlamıyoruz
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host("localhost", "/", h => {
                        h.Username("guest");
                        h.Password("guest");
                    });

                   
                });
            });


            return services;
        }
    }
}
