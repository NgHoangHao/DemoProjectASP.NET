using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopProject.DAO;
using ShopProject.Data;
using ShopProject.Model;

namespace ShopProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerDAO _customerDAO;
        private readonly AppDbContext context;

        // 👇 ASP.NET sẽ tự truyền AppDbContext vào đây
        public CustomerController(AppDbContext context)
        {
            this.context = context;
            _customerDAO = new CustomerDAO(context);
        }

        [HttpPost("add")]
        public IActionResult AddCustomer([FromBody] Customer customer)
        {
            _customerDAO.addCustomer(customer);
            return Ok("✅ Thêm khách hàng thành công!");
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel loginInfo)
        {
            List<Customer> customersList = context.Customers.ToList();
            foreach (Customer e in customersList)
            {
                if (loginInfo.Email.Equals(e.Email) && loginInfo.Password.Equals(e.Password))
                {
                    return Ok("✅ Đăng nhập thành công!");
                }
            }
            return Unauthorized("❌ Sai email hoặc mật khẩu!");
        }
        [HttpGet("find")]
        public IActionResult GetCustomer([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("❌ Email không hợp lệ!");

            var customer = _customerDAO.GetCustomerByEmail(email);
            if (customer == null)
                return NotFound("❌ Không tìm thấy khách hàng với email này!");

            return Ok(customer);
        }

    }
}
