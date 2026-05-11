using System;
using System.Collections.Generic;
using System.Text;

namespace CloudGames.Notifications.Application.IntegrationEvents.Purchases
{
    public class PurchaseCreatedIntegrationEvent
    {
        public Guid UserId { get; set; }
        public Guid GameId { get; set; }
        public decimal Price { get; set; }
        public string Email { get; set; } = string.Empty;
        public PaymentStatus Status { get; set; }
    }
}

public enum PaymentStatus
{
    Approved,
    Rejected
}
