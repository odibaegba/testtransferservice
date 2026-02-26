using TransferService.Api.Models;

namespace TransferService.Api.Services;

public interface ITransfer
{
    Task<TransferResponse> TransferAsync(TransferRequestDto request);
}