using Microsoft.AspNetCore.Mvc;
using ShopProject.DAO;
using ShopProject.Data;
using ShopProject.Model;
using System;

namespace ShopProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly OrderDAO _orderDAO;

        public OrderController(AppDbContext context)
        {
            _orderDAO = new OrderDAO(context);
        }


        [HttpPost("add")]
        public IActionResult AddProductToCustomerOrder([FromQuery] string email, [FromBody] Product product)
        {
            try
            {
                _orderDAO.AddProductToCustomerOrder(email, product);
                return Ok(new { message = $"✅ Đã thêm sản phẩm '{product.name}' vào đơn hàng của {email}" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        
        [HttpGet("total")]
        public IActionResult GetTotalAmountByEmail([FromQuery]string email)
        {
            try
            {
                decimal sum = _orderDAO.CalculateTotalAmountByEmail(email);
                return Ok(sum);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
