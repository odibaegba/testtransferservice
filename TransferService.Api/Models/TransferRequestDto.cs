using System.ComponentModel.DataAnnotations;

namespace TransferService.Api.Models;

public record TransferRequestDto
{
    [Required]
    public long SenderId { get; set; } 
    
    [Required]
    public long ReceiverId { get; set; } 
    
    [Range(0.01, 1_000_000_000)]
    public decimal Amount { get; set; } 

}