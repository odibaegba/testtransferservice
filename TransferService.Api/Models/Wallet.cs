namespace TransferService.Api.Models;

public class Wallet
{
    public long Id { get; set; }

    public decimal Balance { get; set; }

    public decimal DailyTransferLimit { get; set; }

    public decimal TransferredToday { get; set; }
    
    public byte[] RowVersion { get; set; } = default!;
}