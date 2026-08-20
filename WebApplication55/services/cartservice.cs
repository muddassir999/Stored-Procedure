using Microsoft.Data.SqlClient;
using WebApplication55.dto;
using WebApplication55.Interface;
using WebApplication55.Data;
using Microsoft.EntityFrameworkCore;
using WebApplication55.model;
namespace WebApplication55.services
{
    public class cartservice : ICartService
    {
        private readonly AppDbContext _context;

        public cartservice(AppDbContext context)
        {
            _context = context;
        }
        public async  Task<cartdto> AddtoCart (cartdto cart)
        {
            var parameter = new[] {
            new SqlParameter("@UserId",cart.UserId),
            new SqlParameter("@ProductId",cart.ProductId),
            new SqlParameter("@Quantity",cart.Quantity)
            };
           await _context.Database.ExecuteSqlRawAsync("EXEC AddtoCart @UserId,@ProductId,@Quantity", parameter);
           return cart;
        }

       public async  Task<List<cartitem>> GetCart(int  userid)
        {
            var parameter = new[] {
            new SqlParameter("@UserId",userid),
            
            };
            var cartItems= await _context.Database.SqlQueryRaw<cartitem>("EXEC gettoCart @UserId", parameter).ToListAsync();
            return cartItems;
        }
        public async Task<int> UpdateCartQuantity(int cartItemId, int userId, int quantity)
        {
            var parameters = new[]
            {
        new SqlParameter("@CartItemId", cartItemId),
        new SqlParameter("@UserId", userId),
        new SqlParameter("@Quantity", quantity)
    };

            return await _context.Database.ExecuteSqlRawAsync("EXEC updateCartQuantity @CartItemId, @UserId, @Quantity", parameters);
        }

        public async Task<int> removeCart(int cartItem, int userId)
        {
            var parameter = new[] {
                new SqlParameter("@CartItemId",cartItem),
            new SqlParameter("@UserId",userId),

            };
            var cartItems = await _context.Database.ExecuteSqlRawAsync("EXEC removeCart @CartItemId,@UserId", parameter);
            return cartItems;
        }

    }
}
