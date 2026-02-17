using EcommAPI.DatabaseContext;
using EcommAPI.Dto;
using EcommAPI.Models;
using EcommAPI.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace EcommAPI.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;

        public PaymentService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<ApiResponse<string>> ProcessPaymentAsync(
             string idempotencyKey,
             CreatePaymentRequest request)
        {
            // 1️⃣ Check idempotency
            var existingKey = await _context.IdempotencyKeys
                .FirstOrDefaultAsync(x => x.IdempotencyKeyValue == idempotencyKey);

            if (existingKey != null)
            {
                return new ApiResponse<string>(
                    existingKey.StatusCode,
                    existingKey.ResponseData);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.orders
                    .FirstOrDefaultAsync(o => o.Id == request.OrderId);

                if (order == null)
                    return new ApiResponse<string>(404, "Order not found");

                if (order.Status == "Paid")
                    return new ApiResponse<string>(409, "Order already paid");

                // 2️⃣ Create payment
                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    PaymentReference = Guid.NewGuid().ToString(),
                    Amount = order.TotalAmount,
                    Currency = order.Currency,
                    Status = "Success",
                    PaymentProvider = "MockGateway",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Payments.Add(payment);

                // 3️⃣ Update order status
                order.Status = "Paid";

                // 4️⃣ Store idempotency key (inside same transaction)
                _context.IdempotencyKeys.Add(new IdempotencyKey
                {
                    Id = Guid.NewGuid(),
                    IdempotencyKeyValue = idempotencyKey,
                    ResponseData = "Payment successful",
                    StatusCode = 201,
                    ExpiryAt = DateTime.UtcNow.AddHours(24)
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<string>(201, "Payment successful");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
