using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.DTO_s
{
    public class TicketSummaryRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> Comments { get; set; }
    }
}
