using CorporateMemory.Application.DTO_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Services
{
    public interface ITicketSummarizationService
    {
        // Dışarıdan bir liste halinde string (yorumlar) alır ve geriye tek bir özet metni döner.
        Task<string> SummarizeTicketAsync(TicketSummaryRequest request, CancellationToken cancellationToken = default);
    }
}
