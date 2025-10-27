using Microsoft.AspNetCore.Mvc;
using ShopProject.Data;
using ShopProject.Model;
using ShopProject.DAO;
namespace ShopProject.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ProductDAO productDAO;

        public ProductController(AppDbContext context)
        {
            _context = context;
            productDAO = new ProductDAO(context);
        }
        [HttpGet("all")]
        public IActionResult GetAllProducts()
        {
            return Ok(productDAO.GetAllProduct());
        }
        [HttpGet("find")]
        public IActionResult GetProduct([FromQuery] string email) {
            if (email == null) {
                return BadRequest("Email is invalid");
            }
            return Ok(productDAO.GetProductByCustomer(email));

        }

    }
}
