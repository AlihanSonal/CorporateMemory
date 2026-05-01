using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Services
{
    public interface IChatService
    {
        IAsyncEnumerable<string> AskQuestionStreamAsync(string question, CancellationToken cancellationToken = default);
    }
}
