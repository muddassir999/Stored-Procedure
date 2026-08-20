using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication55.Data;
using WebApplication55.dto;
using WebApplication55.Interface;
using WebApplication55.model;

namespace WebApplication55.services
{
    public class orderService:IOrderService
    {
        private readonly AppDbContext _context;
        public orderService(AppDbContext context)
        {
            _context = context;
        }

      public async  Task<int> OrderPlace(orderDto order)
        {
            var parameter = new[] {
            new SqlParameter("@UserId",order.UserId),
            new SqlParameter("@PaymentMethod",order.PaymentMethod),
            new SqlParameter("@ShippingAddress",order.ShippingAddress),
            };

            var result = await _context.Database.ExecuteSqlRawAsync("EXEC orderpost @UserId,@PaymentMethod,@ShippingAddress", parameter);
            return result;
        }

        public async Task<string> Orderdetials(int userId)
        {
            var parameter = new[] {
            new SqlParameter("@UserId",userId)
            };
            var list = await _context.Database.SqlQueryRaw<string>("EXEC getOrderss @UserId", parameter).ToListAsync();
            return list.FirstOrDefault() ??"[]";
        }

        public async Task<string> GetOrderById(int orderId)
        {
            var parameter = new[] {
            new SqlParameter("@orderId",orderId)
            };
            var result = await _context.Database.SqlQueryRaw<string>("EXEC GetOrderByOrderId @orderId", parameter).ToListAsync();
            return result.FirstOrDefault();

        }

        public  async Task<string> updateStatus(updateStatus update)
        {

            var parameter = new[] {
            new SqlParameter("@OrderId",update.OrderId),
             new SqlParameter("@OrderStatus",update.OrderStatus),
              new SqlParameter("@PaymentStatus",update.PaymentStatus),
              new SqlParameter("@ShippingAddress",update.ShippingAddress),
            };
            var result = await _context.Database.ExecuteSqlRawAsync("Exec updateOrder @OrderId,@OrderStatus,@PaymentStatus,@ShippingAddress", parameter);

            return result.ToString(); 
        }
    }
}
