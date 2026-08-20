using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication55.dto;
using WebApplication55.Interface;

namespace WebApplication55.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost]
        [Route("AddtoCart")]
        public async Task<IActionResult> AddtoCart(cartdto cart)
        {
            await _cartService.AddtoCart(cart);
            return Ok(new { status = true, message = "AddtoCart Compelete Successfully" });  
        }
        [HttpGet]
        [Route("gettoCart")]
        public async Task<IActionResult> Cart(int userId)
        {
           var data=await _cartService.GetCart(userId);
            return Ok(new { status = true,errors=new string[] { },responseData=new {Items=data } });
        }
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(int cartItemId ,int userId)
        {
            var data = await _cartService.removeCart(cartItemId,userId);
            return Ok(new { status = true, message="CartItem Remove Successfully" });
        }
        [HttpPut]
        [Route("UpdateQuantity")]
        public async Task<IActionResult> UpdateQuantity([FromQuery] int cartItemId, [FromQuery] int userId, [FromQuery] int quantity)
        {
            var rowsAffected = await _cartService.UpdateCartQuantity(cartItemId, userId, quantity);

        
            
                return Ok(new { status = true, message = "Cart updated successfully" });
            

            //return BadRequest(new { status = false, message = "Item not found or unauthorized" });
        }
    }
}
