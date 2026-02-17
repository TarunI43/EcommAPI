using EcommAPI.Dto;
using EcommAPI.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EcommAPI.Controllers
{
    [ApiController]
    [EnableRateLimiting("standard")]
    [Route("api/v1/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var order = await _orderService.CreateOrderAsync(request.UserId, request);
            return CreatedAtAction(nameof(GetById),
                new
                {
                    id = order.Id
                }, order);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var getorderinfo = await _orderService.GetOrderByIdAsync(id);
            return Ok(getorderinfo);
        }
    }
}
