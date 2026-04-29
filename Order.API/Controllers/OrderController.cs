using Microsoft.AspNetCore.Mvc;
using Order.ApplicationCore.Contracts.Services;
using Order.ApplicationCore.Entities;
using Order.ApplicationCore.Models.Request;
using OrderEntity = Order.ApplicationCore.Entities.Order;

namespace Order.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/order
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET: api/order/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        // GET: api/order/customer/10
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var orders = await _orderService.GetOrdersByCustomerIdAsync(customerId);
            return Ok(orders);
        }

        // POST: api/order
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderRequestModel model)
        {
            var order = new OrderEntity
            {
                Id = model.Id,
                Order_Date = model.Order_Date,
                CustomerId = model.CustomerId,
                CustomerName = model.CustomerName,
                PaymentMethodId = model.PaymentMethodId,
                PaymentName = model.PaymentName,
                ShippingAddress = model.ShippingAddress,
                ShippingMethod = model.ShippingMethod,
                BillAmount = model.BillAmount,
                Order_Status = model.Order_Status,
                OrderDetails = model.OrderDetails.Select(d => new OrderDetail
                {
                    Id = d.Id,
                    OrderId = d.Order_Id,
                    Product_Id = d.Product_Id,
                    Product_name = d.Product_name,
                    Qty = d.Qty,
                    Price = d.Price,
                    Discount = d.Discount
                }).ToList()
            };

            var created = await _orderService.CreateOrderAsync(order);
            return Ok(created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderRequestModel model)
        {
            var order = new OrderEntity
            {
                Id = id,
                Order_Date = model.Order_Date,
                CustomerId = model.CustomerId,
                CustomerName = model.CustomerName,
                PaymentMethodId = model.PaymentMethodId,
                PaymentName = model.PaymentName,
                ShippingAddress = model.ShippingAddress,
                ShippingMethod = model.ShippingMethod,
                BillAmount = model.BillAmount,
                Order_Status = model.Order_Status,
                OrderDetails = model.OrderDetails.Select(d => new OrderDetail
                {
                    Id = d.Id,
                    OrderId = d.Order_Id,
                    Product_Id = d.Product_Id,
                    Product_name = d.Product_name,
                    Qty = d.Qty,
                    Price = d.Price,
                    Discount = d.Discount
                }).ToList()
            };

            var updated = await _orderService.UpdateOrderAsync(order);
            if (updated == null) return NotFound();

            return Ok(updated);
        }


        // DELETE: api/order/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _orderService.DeleteOrderAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
