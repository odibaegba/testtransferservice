namespace TransferService.Api.Models;

public class TransferFunds
{
    public Guid TransferId { get; set; } = Guid.NewGuid();
    public DateTime TransferDate { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public Guid AccountId { get; set; }
    public string SenderAccountId { get; set; } = string.Empty;
    public string DestinationAccountId { get; set; } = string.Empty;

}