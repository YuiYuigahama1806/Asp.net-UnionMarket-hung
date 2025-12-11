using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnionMarket.Models.Entities
{
    public class ExportProduct
    {
        [Key]
        public int Id { get; set; }

        [Column("Source1")]
        [Required, MaxLength(100)]
        public string Source { get; set; }

        [Column("Phone1")]
        [MaxLength(20)]
        public string Phone { get; set; }

        [Column("ReceiverPhone1")]
        [MaxLength(20)]
        public string ReceiverPhone { get; set; }

        [Column("CustomerCode1")]
        [MaxLength(50)]
        public string CustomerCode { get; set; }

        [Column("CustomerName1")]
        [MaxLength(100)]
        public string CustomerName { get; set; }

        [Column("PaymentMethod1")]
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        [Column("Status1")]
        [MaxLength(50)]
        public string Status { get; set; }

        [Column("Address1")]
        [MaxLength(255)]
        public string Address { get; set; }

        [Column("Product1")]
        [MaxLength(255)]
        public string Product { get; set; }

        [NotMapped]
        public bool isSelected { get; set; } = false;
    }
}
