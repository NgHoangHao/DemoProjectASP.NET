using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopProject.Model
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [Column("order_id")]
        public int Id { get; set; }
        [Column("customer_id")]
        public int CustomerId { get; set; }
    }
}
