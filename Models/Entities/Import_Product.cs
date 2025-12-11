using System;
namespace UnionMarket.Models.Entities
{
    public class Import_Product
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = null!;

        public string Supplier { get; set; } = "";

        public DateTime Created { get; set; }

        public DateTime? Approved { get; set; }

        public int Quantity { get; set; }

        public decimal Total { get; set; }

        public string Status { get; set; } = "Chờ";

        public string Note { get; set; } = "";
    }
}
