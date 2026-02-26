namespace TransferService.Api.Models;

public class WalletTransaction
{
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public long SenderId { get; set; }

    public long ReceiverId { get; set; }

    public decimal Amount { get; set; }

    public TransactionStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum TransactionStatus
{
    Pending,
    Completed,
    Failed
}