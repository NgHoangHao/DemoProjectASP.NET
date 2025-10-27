
using ShopProject.Model;
using ShopProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace ShopProject.DAO
{

    public class ProductDAO
    {
        private readonly AppDbContext context;
        public ProductDAO(AppDbContext context)
        {
            this.context = context;

        }
        public List<Product> GetAllProduct()
        {
            var products = context.Products.ToList();
            return products;
        }
        public List<Product> GetProductByCustomer([FromQuery]string email)
        {
            List<Product> products= new List<Product>();
            int id = context.Customers.FirstOrDefault(cus => cus.Email.Equals(email)).Id;
            var list = context.OrderDetails.ToList();
            foreach(var e in list)
            {
                if (id == context.Orders.FirstOrDefault(o => o.Id == e.OrderId).CustomerId)
                {
                    Product product = context.Products.FirstOrDefault(p => p.id == e.ProductId);
                    product.quantity=e.Quantity;
                    products.Add(product);
                }
            }
            return products;
        }
    }
}
