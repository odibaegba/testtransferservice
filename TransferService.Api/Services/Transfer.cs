using TransferService.Api.Models;

namespace TransferService.Api.Services;

public class Transfer : ITransfer
{
    //private const string senderID = "123456789";
    private const string receiverID = "223456789";
    private readonly ILogger<Transfer> _logger;

    public Transfer(ILogger<Transfer> logger)
    {
        _logger = logger;   
    }
    public Task<TransferResponse> TransferAsync(TransferRequestDto request)
    {
        throw new NotImplementedException();
    }
}