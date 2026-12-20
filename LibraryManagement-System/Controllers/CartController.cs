
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using LibraryManagement_System.Models;

namespace LibraryManagement_System.Controllers
{
    public class CartController : Controller
    {
        private List<CartItem> GetCart()
        {
            if (Session["Cart"] == null)
            {
                Session["Cart"] = new List<CartItem>();
            }

            return (List<CartItem>)Session["Cart"];
        }

        // Display shopping cart / bill
        public ActionResult Index()
        {
            return View(GetCart());
        }

        // Add a book to the cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(string isbn)
        {
            using (LibraryContext db = new LibraryContext())
            {
                var book = db.Books.FirstOrDefault(
                    b => b.ISBN == isbn
                );

                if (book == null)
                    return HttpNotFound();

                decimal price = BookPricing.GetPrice(book.ISBN);

                if (price <= 0)
                    return HttpNotFound();

                var cart = GetCart();

                var existingItem = cart.FirstOrDefault(
                    x => x.ISBN == isbn
                );

                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ISBN = book.ISBN,
                        Title = book.Title,
                        Author = book.Author,
                        Price = price,
                        Quantity = 1
                    });
                }

                Session["Cart"] = cart;
            }

            // Show the bill immediately
            return RedirectToAction("Index");
        }

        // Remove a book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(string isbn)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ISBN == isbn);

            if (item != null)
                cart.Remove(item);

            Session["Cart"] = cart;

            return RedirectToAction("Index");
        }

        // Update quantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(string isbn, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ISBN == isbn);

            if (item != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;
            }

            Session["Cart"] = cart;

            return RedirectToAction("Index");
        }
    }
}
