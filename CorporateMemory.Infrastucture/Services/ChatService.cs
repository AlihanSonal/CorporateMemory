using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Services
{
    public class ChatService : IChatService
    {
        private readonly IDocumentRepository _repository;
        private readonly ITextEmbeddingGenerationService _embeddingService;
        private readonly IChatCompletionService _chatService;

        public ChatService(
            IDocumentRepository repository,
            ITextEmbeddingGenerationService embeddingService,
            IChatCompletionService chatService)
        {
            _repository = repository;
            _embeddingService = embeddingService;
            _chatService = chatService;
        }

        // [EnumeratorCancellation] attribute'u, IAsyncEnumerable kullanırken CancellationToken'ın doğru çalışması için Best Practice'tir.
        public async IAsyncEnumerable<string> AskQuestionStreamAsync(
            string question,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            // 1. Soruyu Vektöre Çevir ve DB'de Ara
            var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question, cancellationToken: cancellationToken);
            var vector = new Pgvector.Vector(questionEmbedding.ToArray());
            var relatedChunks = await _repository.GetNearestChunksAsync(vector, 3, cancellationToken);
            var contextText = string.Join("\n", relatedChunks.Select(c => c.TextContent));

            // 2. ChatHistory ile Rolleri Belirle (Dilin kaymasını engeller)
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage($"""
        Sen kurumsal bir asistanısın. Aşağıdaki [BELGE] içeriğini kullanarak kullanıcı sorusunu yanıtla.
        Kurallar:
        1. Sadece verilen metne dayanarak cevap ver.
        2. Eğer cevap metinde yoksa "Bu bilgiye sahip değilim" de, uydurma.
        3. Yanıtı profesyonel ve kısa tut.
        4. Yanıtını KESİNLİKLE TÜRKÇE yaz.

        [BELGE]:
        {contextText}
        """);

            chatHistory.AddUserMessage(question);

            // 3. SİHİRLİ SATIR: Tüm cevabı beklemek yerine "Streaming" metodunu çağırıyoruz
            var responseStream = _chatService.GetStreamingChatMessageContentsAsync(chatHistory, cancellationToken: cancellationToken);

            // 4. Llama 3'ten kelimeler (chunk) geldikçe, onları hemen dışarı fırlat (yield return)
            await foreach (var chunk in responseStream)
            {
                if (chunk.Content != null)
                {
                    yield return chunk.Content; // Kelimeyi yakala ve beklemeden fırlat!
                }
            }
        }
    }
}
