using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Contracts;
using CorporateMemory.Domain.Entities;
using MassTransit;
using MassTransit.Transports;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Worker.Consumers
{
    public class TaskCreatedEventConsumer : IConsumer<ITaskCreatedEvent>
    {
        private readonly ITaskVectorRepository _repository;
        private readonly ITextEmbeddingGenerationService _embeddingService;
        private readonly ITaskService _taskService;
        private readonly IPublishEndpoint _publishEndpoint;
        public TaskCreatedEventConsumer(ITaskVectorRepository repo, ITextEmbeddingGenerationService embeddingService,ITaskService taskService,IPublishEndpoint publishEndpoint)
        {
            _repository = repo;
            _embeddingService = embeddingService;
            _taskService = taskService;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Consume(ConsumeContext<ITaskCreatedEvent> context)
        {
            var message = context.Message;
            var combinedText = $"Başlık: {message.Title}\nAçıklama: {message.Description}";

            // 1. Metni vektöre çevir
            var embeddingResult = await _embeddingService.GenerateEmbeddingAsync(combinedText);

            // 2. Kendi AI veritabanına (TaskVectorRecord) kaydet
            var record = new TaskVectorRecord
            {
                Id = Guid.NewGuid(),
                TaskId = message.TaskId,
                OrganizationId = message.OrganizationId,
                Embedding = new Vector(embeddingResult.ToArray())
            };

            await _repository.AddAsync(record);
            Console.WriteLine($"[YENİ VEKTÖR] {message.TaskId} ID'li görev başarıyla haritalandı.");
            
            var similarTaskIds = await _taskService.GetSimiliarTaskIds(combinedText);
            similarTaskIds.Remove(message.TaskId);

            if (similarTaskIds.Any())
            {
                await _publishEndpoint.Publish<ISimilarTasksDetectedEvent>(new SimilarTasksDetectedEvent
                {
                    OriginalTaskId = message.TaskId,
                    OrganizationId = message.OrganizationId,
                    SimilarTaskIds = similarTaskIds
                });

                Console.WriteLine($"[YAPAY ZEKA] {message.TaskId} ID'li görev için {similarTaskIds.Count} adet benzer görev tespit edildi! Mesaj yola çıktı.");
            }
            else
            {
                Console.WriteLine($"[YAPAY ZEKA] {message.TaskId} ID'li görev benzersiz, sorun yok.");
            }


        }
    }
}
