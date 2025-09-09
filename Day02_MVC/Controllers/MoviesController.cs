using Day02_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day02_MVC.Controllers
{
        // Controller has Actions
    public class MoviesController: Controller // MVC Controller
    {
        // BaseURL/Movies/GetMovies?Id=10&name=abc => want the movie whoose id is 10
        [NonAction] // But does't make sense
        // Action is by deuflt get and return any thing but will return string by default
        public void DeleteMovie()
        {

        }
        public string Index()
        {
            return "hello from index";
        }
        //public IActionResult GetMovie(int? Id,string name)
        //{
        //    ContentResult result = new ContentResult();
        //    result.Content = $"Movie with Name {name}</br>, and Id {Id}";
        //    result.ContentType = "text/html";
        //    result.StatusCode = 800; // not recommended
        //    return result;
        //    //Console.WriteLine($"Movie with Name {name}, and Id {Id}");

        ////Movies/GetMovies
        //}

        public IActionResult GetMovie(int? Id,string name)
        {
            // Id = 0 => Bad Request
            // Id < 10 => Not Found
            // Id >= 10 => Movie
            if (Id == 0)
            {
                // Bad Request
                return BadRequest();
            }
            else if (Id < 10)
            {
                // Not Found
                return NotFound();
            }
            else
            {
                // Movie
                return Content($"Movie with Name {name}</br>, and Id {Id}", "text/html");
            }

        }
        public IActionResult TestRedirectionAction()
        {
            return RedirectToRoute("Defult",new { controller="Movies",action="GetMovie"}); // redirecct to route
            //return RedirectToAction(nameof(GetMovie), "Movies",new {Id=10,name="hamada"}); // redirect to action
            //return RedirectToAction("GetMovie", new { Id = 20, name = "abc" });
            //return Redirect("https://localhost:44334/Index");
            //return Redirect("https://www.netflix.com/eg-en/");
        }

        [HttpPost]
        public IActionResult TestModelBinding([FromQuery]int Id,string name )
        {
            return Content($"Hello:{name} , ur Id:{Id}");
        }
        // From header dones't worl with complex types
        [HttpGet]
        public IActionResult AddMovie([FromBody]Movie movie,string Title,int Id)
        {
            if(movie is null)
                return BadRequest();

            return Content($"Movie with Title {movie.Title}</br>, and Id {movie.Id}", "text/html");
        }

        public IActionResult Collection(int[]arr)
        {
            return Content("Ok");
        }
    }
}
