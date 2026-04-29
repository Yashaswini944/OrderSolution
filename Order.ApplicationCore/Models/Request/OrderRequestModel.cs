using System;
using System.Collections.Generic;
using System.Text;

namespace Order.ApplicationCore.Models.Request
{
    public class OrderRequestModel
    {
        public int Id { get; set; }
        public DateTime Order_Date { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int PaymentMethodId { get; set; }
        public string PaymentName { get; set; }
        public string ShippingAddress { get; set; }
        public string ShippingMethod { get; set; }
        public decimal BillAmount { get; set; }
        public string Order_Status { get; set; }

        public List<OrderDetailRequestModel> OrderDetails { get; set; }
    }

    public class OrderDetailRequestModel
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int Product_Id { get; set; }
        public string Product_name { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }
}


