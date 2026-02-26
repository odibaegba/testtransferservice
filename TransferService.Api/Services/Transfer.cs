using TransferService.Api.Models;
using Microsoft.EntityFrameworkCore;
using TransferService.Api.Context;
using TransferService.Api.Models;
using TransactionStatus = TransferService.Api.Models.TransactionStatus;

namespace TransferService.Api.Services;

public class Transfer : ITransfer
{
    private readonly TransferDbContext _context;
    private readonly ILogger<Transfer> _logger;

    public Transfer(ILogger<Transfer> logger, TransferDbContext context)
    {
        _logger = logger;  
        _context = context;
    }
    public async Task<TransferResponse> TransferAsync(TransferRequestDto request)
    {
        if (request == null || request.Amount <= 0)
            return new TransferResponse { Success = false, Message = "Invalid request" };

        if (request.SenderId == request.ReceiverId)
            return new TransferResponse { Success = false, Message = "Cannot transfer to self" };

        await using var dbTransaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var sender = await _context.Wallets
                .FirstOrDefaultAsync(x => x.Id == request.SenderId);

            var receiver = await _context.Wallets
                .FirstOrDefaultAsync(x => x.Id == request.ReceiverId);

            if (sender == null || receiver == null)
                return new TransferResponse { Success = false, Message = "Wallet not found" };
            
            if (sender.Balance < request.Amount)
                return new TransferResponse { Success = false, Message = "Insufficient balance" };
            
            if (sender.TransferredToday + request.Amount > sender.DailyTransferLimit)
                return new TransferResponse { Success = false, Message = "Daily transfer limit exceeded" };
            
            var transaction = new WalletTransaction
            {
                SenderId = request.SenderId,
                ReceiverId = request.ReceiverId,
                Amount = request.Amount,
                Status = TransactionStatus.Pending
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
            
            sender.Balance -= request.Amount;
            sender.TransferredToday += request.Amount;
            
            receiver.Balance += request.Amount;
            
            transaction.Status = TransactionStatus.Completed;

            await _context.SaveChangesAsync();
            await dbTransaction.CommitAsync();

            _logger.LogInformation(
                "Transfer Successful | TxnId: {TxnId} | From: {Sender} | To: {Receiver} | Amount: {Amount}",
                transaction.TransactionId, request.SenderId, request.ReceiverId, request.Amount);

            return new TransferResponse
            {
                Success = true,
                Message = $"Transfer successful. TransactionId: {transaction.TransactionId}"
            };
        }
        catch (Exception ex)
        {
            await dbTransaction.RollbackAsync();

            _logger.LogError(ex,
                "Transfer Failed | From: {Sender} | To: {Receiver} | Amount: {Amount}",
                request.SenderId, request.ReceiverId, request.Amount);

            return new TransferResponse
            {
                Success = false,
                Message = "Transfer failed due to system error"
            };
        }
    }
}