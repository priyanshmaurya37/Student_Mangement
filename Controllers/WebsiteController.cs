using Microsoft.AspNetCore.Mvc;
using StudentMangement.Models;

namespace StudentMangement.Controllers
{
    public class WebsiteController : Controller
    {
        private readonly DatabaseConnection connection;
        public WebsiteController(DatabaseConnection connection)
        {
            this.connection = connection;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Savedata(contact data)
        {
            connection.contact.Add(data);
            connection.SaveChanges();
            return Content("Data fill successfully");
        }
    }
}
