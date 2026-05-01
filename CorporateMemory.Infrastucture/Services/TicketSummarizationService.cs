using CorporateMemory.Application.DTO_s;
using CorporateMemory.Application.Interfaces.Services;
using Microsoft.SemanticKernel.ChatCompletion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Services
{
    public class TicketSummarizationService : ITicketSummarizationService
    {
        private readonly IChatCompletionService _chatService;

        public TicketSummarizationService(IChatCompletionService chatService)
        {
            _chatService = chatService;
        }

        public async Task<string> SummarizeTicketAsync(TicketSummaryRequest request, CancellationToken cancellationToken = default)
        {
            // 1. Liste halindeki yorumları tek metne dönüştür
            var commentsText = request.Comments != null && request.Comments.Any()
                ? string.Join("\n- ", request.Comments)
                : "Bu görev için henüz yorum yapılmamış.";

            // 2. ChatHistory ile Rolleri Belirle
            var chatHistory = new ChatHistory();

            // SİSTEM MESAJI: Kuralları ve formatı belirliyoruz
            chatHistory.AddSystemMessage("""
                Sen kıdemli bir yazılım proje yöneticisisin. Sana bir Jira görevinin (ticket) başlığı, açıklaması ve yorumları verilecek.
                Kurallar:
                1. Görevin mevcut durumunu, alınan kararları ve bekleyen işleri analiz et.
                2. Sonucu kısa, profesyonel ve 3 maddelik bir özet halinde sun.
                3. Cevabını KESİNLİKLE TÜRKÇE olarak ver.
                """);

            // KULLANICI MESAJI: Görevin detaylarını veriyoruz
            chatHistory.AddUserMessage($"""
                    Görev Başlığı: {request.Title}
                    Görev Açıklaması: {request.Description}
        
                    Kullanıcı Yorumları:
                    - {commentsText}
                    """);

            // 3. Llama 3'e gönder
            var response = await _chatService.GetChatMessageContentAsync(chatHistory, cancellationToken: cancellationToken);

            return response.ToString();
        }
    }
}
