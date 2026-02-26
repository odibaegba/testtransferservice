namespace TransferService.Api.Models;

public class Transactions
{
    public string TransactionId { get; set; } = string.Empty;
    public User User { get; set; } = new User();
    public string ReceiverId { get; set; } = string.Empty;
    public decimal TransactionAmount { get; set; }
    public string TransactionStatus { get; set; } = "Pending";
}