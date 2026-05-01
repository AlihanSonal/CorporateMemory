using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Contracts;
using CorporateMemory.Domain.Entities;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Services
{
    public class DocumentProcessingService : IDocumentProcessingService
    {
        private readonly IDocumentRepository _repository;
        private readonly ITextEmbeddingGenerationService _embeddingService;

        public DocumentProcessingService(
            IDocumentRepository repository,
            ITextEmbeddingGenerationService embeddingService)
        {
            _repository = repository;
            _embeddingService = embeddingService;
        }

        public async Task ProcessDocumentAsync(IDocumentUploadedEvent message, CancellationToken cancellationToken = default)
        {
            // 1. Dosyayı API'nin kaydettiği diskten oku
            if (!File.Exists(message.FilePath))
                throw new FileNotFoundException("Dosya bulunamadı!", message.FilePath);

            string extractedText = await File.ReadAllTextAsync(message.FilePath, cancellationToken);

            // 2. Metni Parçala (Chunking)
            var paragraphs = extractedText.Split(new[] { "\n\n", "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            var document = new Document
            {
                Id = message.DocumentId,
                FileName = message.FileName,
                ContentType = message.ContentType,
                Chunks = new List<DocumentChunk>()
            };

            // 3. Vektörleri Çıkar (Yapay Zeka Devrede)
            foreach (var para in paragraphs)
            {
                var embedding = await _embeddingService.GenerateEmbeddingAsync(para, cancellationToken: cancellationToken);

                document.Chunks.Add(new DocumentChunk
                {
                    Id = Guid.NewGuid(),
                    TextContent = para,
                    Embedding = new Vector(embedding.ToArray())
                });
            }

            // 4. Veritabanına Kaydet
            await _repository.AddDocumentAsync(document);

            // 5. TEMİZLİK (Best Practice): İşlem bittiğine göre diski şişirmemek için geçici dosyayı siliyoruz!
            if (File.Exists(message.FilePath))
            {
                File.Delete(message.FilePath);
            }
        }
    }
}
