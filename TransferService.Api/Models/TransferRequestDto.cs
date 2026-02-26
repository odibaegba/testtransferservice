namespace TransferService.Api.Models;

public record TransferRequestDto
{
    public long SenderId { get; set; } 
    public long ReceiverId { get; set; } 
    public decimal Amount { get; set; } 

}