using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication55.dto;
using WebApplication55.Interface;

namespace WebApplication55.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
    private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        [Route("OrderPlaced")]
        public async Task<IActionResult> orderPlaced([FromBody] orderDto order)
        {
        await _orderService.OrderPlace(order);
            return Ok(new { message = "Order Placed SuccessFully" });    
        }
        [HttpGet]
        [Route("OrderDetails")]
        public async Task<IActionResult> orderdetail(int userId)
        {
            var response = await _orderService.Orderdetials(userId);

            // Agar response null ya empty hai toh empty array bhej do
            if (string.IsNullOrEmpty(response))
            {
                return Content("{\"status\":true,\"data\":[]}", "application/json");
            }

            // Raw JSON string ko direct output karne ke liye Content() use karein
            string finalResponse = $"{{\"status\":true,\"data\":{response}}}";
            return Content(finalResponse, "application/json");
        }

        //[HttpGet]
        [HttpGet("order-details-by-id")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            var response = await _orderService.GetOrderById(orderId);

            // Agar response null ya empty hai toh empty array bhej do
            if (string.IsNullOrEmpty(response))
            {   
                return Content("{\"status\":true,\"data\":[]}", "application/json");
            }

            // Raw JSON string ko direct output karne ke liye Content() use karein
            string finalResponse = $"{{\"status\":true,\"data\":{response}}}";
            return Content(finalResponse, "application/json");
            //return Ok(new { status = true, data = response });
        }
        [HttpPost("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus(updateStatus update)
        {
           await _orderService.updateStatus(update);

            // Agar response null ya empty hai toh empty array bhej do
            return Ok(new { status = true, message = "Update Status Successfully" });
        }
    }

}
