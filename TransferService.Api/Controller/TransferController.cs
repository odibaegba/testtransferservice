using Microsoft.AspNetCore.Mvc;
using TransferService.Api.Models;
using TransferService.Api.Services;

namespace TransferService.Api.Controller;
[ApiController]
[Route("api/v1/[controller]")]
public class TransferController : ControllerBase
{
    private readonly ITransfer _transfer;

    public TransferController(ITransfer transfer)
    {
        _transfer = transfer;   
    }
    
    [HttpPost("transfer")]
    
    public async Task<IActionResult> InitiateTransfer([FromBody] TransferRequestDto request)
    {
        if(!ModelState.IsValid)
            return BadRequest("Invalide request Payload");
        var result = await _transfer.TransferAsync(request);
        return Ok(result);
    }
}