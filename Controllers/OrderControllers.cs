using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using OrderManagementApi.Data;
using OrderManagementApi.Models;
using System.Reflection.PortableExecutable;

namespace OrderManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // All endpoints require authentication
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {
            order.UserName = User.Identity.Name;
            order.TotalAmount = order.Quantity * order.UnitPrice;  // Calculate total

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(new { message = "Order created successfully", order });
        }

        // READ ALL
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var userName = User.Identity.Name;
            var orders = _context.Orders
                .Where(o => o.UserName == userName)
                .ToList();

            return Ok(orders);
        }

        // READ SINGLE
        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var userName = User.Identity.Name;
            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id && o.UserName == userName);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, Order updatedOrder)
        {
            var userName = User.Identity.Name;
            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id && o.UserName == userName);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            order.ProductName = updatedOrder.ProductName;
            order.Quantity = updatedOrder.Quantity;
            order.UnitPrice = updatedOrder.UnitPrice;
            order.TotalAmount = updatedOrder.Quantity * updatedOrder.UnitPrice;

            _context.SaveChanges();

            return Ok(new { message = "Order updated successfully", order });
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var userName = User.Identity.Name;
            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id && o.UserName == userName);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return Ok(new { message = "Order deleted successfully" });
        }
    }
}
