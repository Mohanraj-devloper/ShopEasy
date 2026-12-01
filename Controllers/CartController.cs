using Microsoft.AspNetCore.Mvc;
using ShopEasy.Data;
using ShopEasy.Models;
using System.Text.Json;

namespace ShopEasy.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString("Cart");
            return json == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        public IActionResult Add(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item == null)
                cart.Add(new CartItem { ProductId = product.Id, Name = product.Name, Price = product.Price, Quantity = 1 });
            else
                item.Quantity++;

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == id);
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            if (!GetCart().Any()) return RedirectToAction("Index");
            return View(new Order());
        }

        [HttpPost]
        public IActionResult Checkout(Order order)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");

            order.OrderDate = DateTime.Now;
            order.UserEmail = User.Identity?.Name;

            order.TotalAmount = cart.Sum(c => c.Total);
            order.Items = cart.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                ProductName = c.Name,
                Price = c.Price,
                Quantity = c.Quantity
            }).ToList();

            foreach (var c in cart)
            {
                var product = _context.Products.Find(c.ProductId);
                if (product != null) product.Stock -= c.Quantity;
            }

            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Success", new { id = order.Id });
        }

        public IActionResult Success(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();
            return View(order);
        }
        [Microsoft.AspNetCore.Authorization.Authorize]
        public IActionResult MyOrders()
        {
            var email = User.Identity?.Name;
            var orders = _context.Orders
                .Where(o => o.UserEmail == email)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            return View(orders);
        }
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int change)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item == null) return NotFound();

            item.Quantity += change;
            var removed = item.Quantity <= 0;
            if (removed) cart.Remove(item);

            SaveCart(cart);

            return Json(new
            {
                removed,
                quantity = removed ? 0 : item.Quantity,
                itemTotal = removed ? 0 : item.Total,
                grandTotal = cart.Sum(c => c.Total),
                isEmpty = !cart.Any()
            });
        }
    }
}