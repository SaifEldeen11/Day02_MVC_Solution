using Day02_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day02_MVC.Controllers
{
    public class Home: Controller
    {
        // baseURL/Home/Index
        public IActionResult Index()
        {
            // 1. First overload return view with the same name as the action method => index=>home=>views [return View();]
            // 2. takes a model and pass it to the view and work with it's data [return View(new Movie());] named like action method
            // 3. call view called hamada return View("hamada");
            // 4. call view called hamada and pass it a model [return View("hamada",new Movie());]

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
    }
}
