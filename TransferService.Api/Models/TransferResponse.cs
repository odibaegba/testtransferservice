namespace TransferService.Api.Models;

public record TransferResponse
{
    public bool Success { get; set; } 
    public string Message { get; set; } 

}