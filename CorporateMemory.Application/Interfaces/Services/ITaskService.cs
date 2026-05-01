using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Services
{
    public interface ITaskService
    {
        public  Task<List<Guid>> GetSimiliarTaskIds(string text);
    }
}
