using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopProject.Model
{
    [Table("OrderDetail")]
    public class OrderDetail
    {
        [Key]
        [Column("order_detail_id")]
        public int Id { get; set; }

        [Column("order_id")]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        [Column("product_id")]
        public string ProductId { get; set; }
        [Column("quantity")]
        public int Quantity { get; set; }
    }
}
