using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using MassTransit.Initializers;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CorporateMemory.Infrastucture.Services
{
    public class TaskService:ITaskService
    {
        private readonly ITextEmbeddingGenerationService _embeddingService;
        private readonly ITaskVectorRepository _taskVectorRepository;
        private readonly ICurrentTenantService _currentTenantService;
        public TaskService(ITaskVectorRepository taskVectorRepository , ITextEmbeddingGenerationService embeddingGenerationService, ICurrentTenantService currentTenantService) 
        {
            _embeddingService = embeddingGenerationService;
            _taskVectorRepository = taskVectorRepository;
            _currentTenantService = currentTenantService;


        }

        public async Task<List<Guid>> GetSimiliarTaskIds(string text)
        {
            var searchEmbedding = await _embeddingService.GenerateEmbeddingAsync(text);
            var searchVector = new Vector(searchEmbedding.ToArray());
            var similarRecords =await _taskVectorRepository.GetSimilarVectorsAsync( searchVector, threshold: 0.75, limit: 3);
            // 3. SADECE ID'leri geri dön
            var similarTaskIds = similarRecords.Select(r => r.TaskId).ToList();
            return similarTaskIds;
        }
        
       

        
        
    }
}
