using EcommAPI.Dto;
using EcommAPI.Models;

namespace EcommAPI.Services.Interface
{
    public interface IPaymentService
    {
        Task<ApiResponse<string>> ProcessPaymentAsync(
             string idempotencyKey,
             CreatePaymentRequest request);
    }
}
