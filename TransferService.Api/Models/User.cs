namespace TransferService.Api.Models;

public class User
{
    public string UserId { get; set; } = "4e925d9e-5372-4547-9d58-2e1516dd5ee5";
    public decimal WalletBalance { get; set; } = 1500;
    public string WalletId { get; set; } = "5555555555";
    public decimal DailyTransferLimit { get; set; } = 1000;
    public bool TransferedTody { get; set; } = true;
}