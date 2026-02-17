using EcommAPI.Dto;
using EcommAPI.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EcommAPI.Controllers
{
    [ApiController]
    [Route("api/v1/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentsController(IPaymentService paymentService)
        {
                _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<IActionResult> Pay([FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
            CreatePaymentRequest request)
        {
            var result = await _paymentService.ProcessPaymentAsync(idempotencyKey, request);
            return StatusCode(result.StatusCode,result.Message);
        }

    }
}
