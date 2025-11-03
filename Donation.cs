using System;

namespace Daf.Api.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser Donor { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "ZAR";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsRecurring { get; set; }
        public string PaymentProvider { get; set; }
        public string PaymentReference { get; set; }
    }
}

