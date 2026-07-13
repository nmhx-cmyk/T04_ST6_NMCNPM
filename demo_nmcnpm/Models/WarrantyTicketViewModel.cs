using System;
using System.Collections.Generic;

namespace demo_nmcnpm.Models
{
    public class WarrantyTicketViewModel
    {
        public int TicketId { get; set; }
        public string SerialNumber { get; set; }
        public string CustomerPhone { get; set; }
        public string IssueDescription { get; set; }
        public string TicketStatus { get; set; }
        public DateTime ReceiveDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
