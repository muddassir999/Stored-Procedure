using WebApplication55.dto;
using WebApplication55.model;

namespace WebApplication55.Interface
{
    public interface IOrderService
    {
        public Task<int> OrderPlace(orderDto order);

        public Task<string> Orderdetials(int userId);

        public  Task<string> GetOrderById(int orderId);
        public Task<string> updateStatus(updateStatus update);
    }
}