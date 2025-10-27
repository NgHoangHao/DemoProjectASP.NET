using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopProject.Model
{
    [Table("Customers")]
    public class Customer
    {
        [Key] 
        [Column("Id")]
        public int Id { get; set; }

        [Column("FullName")]
        public string Name { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("Password")]
        public string Password { get; set; }
    }
}
     
