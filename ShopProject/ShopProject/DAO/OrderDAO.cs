using Microsoft.EntityFrameworkCore;
using ShopProject.Data;
using ShopProject.Model;

namespace ShopProject.DAO
{
    public class OrderDAO
    {
        private readonly AppDbContext _context;
        public OrderDAO(AppDbContext context) { _context = context; }
        public void AddProductToCustomerOrder(string email, Product product)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Email == email);


            if (customer == null)
                throw new Exception("❌ Không tìm thấy khách hàng với email này.");
            var inventoryQuantity = _context.Products.FirstOrDefault(p => p.id.Equals(product.id));
            inventoryQuantity.quantity -= 1;
            if (inventoryQuantity.quantity <= 0)
            {
                throw new Exception("Không còn hàng");
            }

            var order = _context.Orders.FirstOrDefault(o => o.CustomerId == customer.Id);
            if (order == null)
            {
                order = new Order
                {
                    CustomerId = customer.Id
                };
                _context.Orders.Add(order);
                _context.SaveChanges(); // ✅ tạo order_id trước khi thêm chi tiết
            }

            var existingDetail = _context.OrderDetails
                .FirstOrDefault(od => od.ProductId == product.id && od.OrderId == order.Id);

            if (existingDetail != null)
            {
                existingDetail.Quantity += 1;
            }
            else
            {
                var newDetail = new OrderDetail
                {
                    ProductId = product.id,
                    Quantity = 1,
                    OrderId = order.Id // ✅ gắn khóa ngoại đúng
                };
                _context.OrderDetails.Add(newDetail);
            }

            _context.SaveChanges();
            Console.WriteLine($"✅ Đã thêm sản phẩm '{product.name}' vào đơn hàng của {customer.Name}.");
        }

        public decimal CalculateTotalAmountByEmail(string email)
        {
            // Tìm khách hàng và load toàn bộ đơn hàng + chi tiết đơn hàng + sản phẩm
            var customer = _context.Customers
                .FirstOrDefault(c => c.Email.Equals(email));

            if (customer == null)
            {
                Console.WriteLine("❌ Không tìm thấy khách hàng với email này.");
                return 0;
            }

            // Tính tổng tiền = sum(Quantity * Product.Price)
            decimal totalAmount = 0;
            var list = _context.OrderDetails.ToList();
            foreach (var e in list)
                if (customer.Id == _context.Orders.FirstOrDefault(o => o.Id == e.OrderId).CustomerId)
                {
                    totalAmount += _context.Products.FirstOrDefault(p => p.id.Equals(e.ProductId)).price * e.Quantity;
                }
            Console.WriteLine($"✅ Tổng số tiền khách hàng {customer.Name} ({email}) phải trả là: {totalAmount:C}");
            return totalAmount;
        }


    }
}
