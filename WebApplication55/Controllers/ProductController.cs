using Azure.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication55.Data;
using WebApplication55.dto;
using WebApplication55.Interface;
using WebApplication55.model;
using WebApplication55.services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebApplication55.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices _productServices;
        public ProductController(IProductServices productServices)
        {
            _productServices = productServices;
        }

        [HttpPost]
        [Route("AddProduct")]
        public async Task<IActionResult> AddProduct(productdto prod)
        {
            try
            {
                if (prod?.ProductId != null && prod.ProductId > 0)
                {
                    await _productServices.AddProduct(prod);
                    return Ok(new { success = true, message = "Product Update Successfully" });
                }
                else
                {

                    await _productServices.AddProduct(prod);
                    return Ok(new { success = true, message = "Product Add Successfully" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GetProductList")]
        public async Task<IActionResult> ProductGet(int pageSize, int pageNumber, string? searchText)
        {
            try
            {

                var data = await _productServices.productList(pageSize, pageNumber, searchText);
                int totalProduct = data.Count();

                // 2. Total pages calculate karna
                int totalPage = pageSize > 0 ? (int)Math.Ceiling((double)totalProduct / pageSize) : 0;
                return Ok(new { success = true, errors = new string[] { }, responseData = new { Items = data }, pageInfo = new { pageNumber = pageNumber, pageSize = pageSize, totalProduct = totalProduct, totalPages = totalPage } });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GetProductById")]
        public async Task<IActionResult> ProductGet([FromQuery] int productId)
        {
            try
            {

                var data = await _productServices.GetProductById(productId);
               
                return Ok(new { success = true, errors = new string[] { }, data = data });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int productId)
        {
            try
            {

                var data = await _productServices.DeleteProduct(productId);

                return Ok(new { success = true, message = "Delete Successfully Compelete" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
