using System;
using System.Text.Json.Serialization;

namespace Order.ApplicationCore.Entities
{
    public class OrderDetail
    {
        public int Id { get; set; }

        public int OrderId { get; set; }      // FK to Order
        public int Product_Id { get; set; }
        public string Product_name { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }

        [JsonIgnore]   // ⭐ REQUIRED FIX
        public Order Order { get; set; }
    }
}
