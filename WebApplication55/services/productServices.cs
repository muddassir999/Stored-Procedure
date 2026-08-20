using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebApplication55.Data;
using WebApplication55.dto;
using WebApplication55.Interface;
using WebApplication55.model;

namespace WebApplication55.services
{
    public class productServices : IProductServices
    {
        private readonly AppDbContext _context;
        public productServices(AppDbContext context)
        {
            _context = context;
        }
        public  async Task<productdto> AddProduct(productdto product)
        {
          
            var parameter = new[] {
            new SqlParameter("@ProductId", SqlDbType.Int) { Value = (product.ProductId == null || product.ProductId == 0) ? DBNull.Value : (object)product.ProductId },            
            new SqlParameter("@ProductName",product.ProductName),
            new SqlParameter("@Description",product.Description),
            new SqlParameter("@Price",product.Price),
            new SqlParameter("@Stock",product.Stock),
            new SqlParameter("@ImageUrl",product.ImageUrl),
            new SqlParameter("@IsActive",1),
            new SqlParameter("@CreatedAt",DateTime.UtcNow)
            };

                await _context.Database.ExecuteSqlRawAsync("EXEC productList @ProductId,@ProductName,@Description,@Price,@Stock,@ImageUrl,@IsActive,@CreatedAt", parameter);
            


            return product;
        }

 
       public  async Task<List<productdto>> productList(int pageSize, int pageNumber, string? searchText)
        {
            var parameter = new[]
            {
                new SqlParameter("@pageSize",pageSize),
                new SqlParameter("@pageNumber",pageNumber),
new SqlParameter("@searchText", string.IsNullOrEmpty(searchText) ? DBNull.Value : (object)searchText)             };
          var products=await _context.Database.SqlQueryRaw<productdto>("EXEC productGetList @pageSize,@pageNumber,@searchText", parameter).ToListAsync();
            return products;
        }

       public async Task<productdto> GetProductById(int productById)
        {
            var findProduct = await _context.Products.FirstOrDefaultAsync((x) => x.ProductId == productById);
            if (findProduct == null)
            {
                return null;
            }
            var parameter = new[] {
            new SqlParameter("@productId",productById)
            };
            var product = await _context.Database.SqlQueryRaw<productdto>("EXEC productById @productId", parameter).ToListAsync();
            
            return product.FirstOrDefault();
        }

        public async Task<int> DeleteProduct(int productById)
        {
            var findProduct = await _context.Products.FirstOrDefaultAsync((x) => x.ProductId == productById);

            if (findProduct == null)
            {
                return 0;
            }
           
            var parameter = new[] {
            new SqlParameter("@productId",productById)
            };
            var product = await _context.Database.ExecuteSqlRawAsync("EXEC DeleteProduct @productId", parameter);

            return product;
        }
    }
} 




