using LeaveManagmentSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagmentSystem.Web.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var data = new TestViewModel
            {
                name = "Jase",
                //DateOfBirth = new DateTime(1985, 6, 27)
            };
            return View(data);
        }
    }
}
