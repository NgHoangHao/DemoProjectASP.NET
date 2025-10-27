using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShopProject.Model
{
    [Table("Product")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        public string id { get; set; }
        [Column("product_name")]
        public string name { get; set; }
        [Column("quantity")]
        public int quantity { get; set; }
        [Column("price")]
        public decimal price { get; set; }
        [Column("image_url")]
        public string url { get; set; }

    }
}
