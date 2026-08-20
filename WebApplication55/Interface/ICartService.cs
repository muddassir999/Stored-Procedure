using WebApplication55.dto;
using WebApplication55.model;

namespace WebApplication55.Interface
{
    public interface ICartService
    {
        public Task<cartdto> AddtoCart(cartdto cart);

        public Task<List<cartitem>> GetCart(int userId);

        public Task<int> removeCart(int cartItem, int userId);

        public Task<int> UpdateCartQuantity(int cartItemId, int userId, int quantity);
    }
}
