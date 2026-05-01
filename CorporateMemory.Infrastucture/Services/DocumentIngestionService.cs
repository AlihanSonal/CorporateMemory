using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Domain.Entities;
using CorporateMemory.Infrastucture.Data;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace CorporateMemory.Infrastucture.Services
{
    public class DocumentIngestionService : IDocumentIngestionService
    {
        private readonly IDocumentRepository _documentRepository;
        // Semantic Kernel'in Vektör (Embedding) üretme servisi
#pragma warning disable SKEXP0001
        private readonly ITextEmbeddingGenerationService _embeddingGenerator;
#pragma warning restore SKEXP0001

        public DocumentIngestionService(
            IDocumentRepository documentRepository,
#pragma warning disable SKEXP0001
            ITextEmbeddingGenerationService embeddingGenerator)
#pragma warning restore SKEXP0001
        {
            _documentRepository = documentRepository;
            _embeddingGenerator = embeddingGenerator;
        }

        public async Task<Guid> ProcessPdfAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
        {
            // 1. PDF'ten tüm metni çıkar (PdfPig kütüphanesi ile)
            var extractedText = ExtractTextFromPdf(fileStream);

            // 2. Metni AI'ın sindirebileceği parçalara (chunk) böl
            // OpenAI için genelde 500-1000 karakterlik/tokenlık parçalar idealdir.
            var chunks = ChunkText(extractedText, 500);

            // 3. Veritabanı için ana Document nesnesini oluştur
            var document = new Document
            {
                FileName = fileName,
                ContentType = contentType
            };

            // 4. Her bir metin parçası (chunk) için yapay zekadan "Vektör" iste
            for (int i = 0; i < chunks.Count; i++)
            {
                var textChunk = chunks[i];

                // AI ile konuşulan an: Metni ver, 1536 boyutlu matematik dizisini (vektör) al!
#pragma warning disable SKEXP0001
                var embeddingData = await _embeddingGenerator.GenerateEmbeddingAsync(textChunk, cancellationToken: cancellationToken);
#pragma warning restore SKEXP0001

                // DocumentChunk nesnesini oluştur ve ana dokümana ekle
                document.Chunks.Add(new DocumentChunk
                {
                    TextContent = textChunk,
                    ChunkIndex = i,
                    // Semantic Kernel'in ReadOnlyMemory<float> tipini, veritabanımızın Vector tipine çeviriyoruz
                    Embedding = new Vector(embeddingData.ToArray())
                });
            }

            // 5. Her şeyi PostgreSQL'e (ve pgvector'e) tek seferde kaydet
            await _documentRepository.AddDocumentAsync(document);

            return document.Id;
        }

        // --- YARDIMCI METOTLAR ---

        private string ExtractTextFromPdf(Stream fileStream)
        {
            using var pdfDocument = PdfDocument.Open(fileStream);
            var text = string.Empty;
            foreach (var page in pdfDocument.GetPages())
            {
                text += page.Text + " ";
            }
            return text;
        }

        private List<string> ChunkText(string text, int maxChunkSize)
        {
            // Çok basit bir "Chunking" (parçalama) algoritması.
            // İleride burayı daha akıllı hale getirip kelimeleri ortadan bölmemesini sağlayabiliriz.
            var chunks = new List<string>();
            for (int i = 0; i < text.Length; i += maxChunkSize)
            {
                int length = Math.Min(maxChunkSize, text.Length - i);
                chunks.Add(text.Substring(i, length));
            }
            return chunks;
        }
    }

}
