using WebApplication55.dto;
using WebApplication55.model;

namespace WebApplication55.Interface
{
    public interface IProductServices
    {
     public  Task<productdto>  AddProduct(productdto product);

     public Task <List<productdto>> productList(int pageSize,int pageNumber,string? searchText);

     public Task<productdto> GetProductById(int productById);

     public Task<int> DeleteProduct(int productId);


    }
}
