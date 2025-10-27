using ShopProject.Data;
using ShopProject.Model;
namespace ShopProject.DAO
{
    public class CustomerDAO
    {
        private readonly AppDbContext context;
        public CustomerDAO(AppDbContext context) { 
            this.context = context;
        }
        public void addCustomer(Customer customer)
        {
            context.Customers.Add(customer);
            context.SaveChanges();
        }
        public Customer GetCustomerByEmail(string email)
        {
            Customer customer = context.Customers.FirstOrDefault(x => x.Email == email);
            return customer;
        }
    }
}
