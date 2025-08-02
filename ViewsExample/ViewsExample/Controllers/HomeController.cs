using Microsoft.AspNetCore.Mvc;
using ViewsExample.Models;

namespace ViewsExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("home")]
        [Route("/")]
        public IActionResult Index()
        {
            List<CityWeather> CW = new List<CityWeather>()
            {
              new CityWeather{  CityUniqueCode = "LDN",
                CityName = "London",
                DateAndTime =Convert.ToDateTime("2030-01-01 8:00"),
                TemperatureFarenheit = 33 },
new CityWeather { CityUniqueCode = "NYC",
                CityName = "NYC",
                DateAndTime =Convert.ToDateTime( "2030-01-01 3:00"),
                TemperatureFarenheit = 60 },
new CityWeather{ CityUniqueCode = "PAR",
                CityName = "Paris",
                DateAndTime = Convert.ToDateTime("2030-01-01 9:00"),
                TemperatureFarenheit = 82 }
            };
            return View(CW);  // system searches for Views/Home/Index.cshtml
                              // return View("CustomView");  system searches for Views/Home/CustomView.cshtml
        }
        [Route("getTemperature/{code?}")] //optional parameter
        public IActionResult getTemperature(string code)
        {
            List<CityWeather> cw = new List<CityWeather>()
            {
              new CityWeather{  CityUniqueCode = "LDN",
                CityName = "London",
                DateAndTime =Convert.ToDateTime("2030-01-01 8:00"),
                TemperatureFarenheit = 33 },
new CityWeather { CityUniqueCode = "NYC",
                CityName = "NYC",
                DateAndTime =Convert.ToDateTime( "2030-01-01 3:00"),
                TemperatureFarenheit = 60 },
new CityWeather{ CityUniqueCode = "PAR",
                CityName = "Paris",
                DateAndTime = Convert.ToDateTime("2030-01-01 9:00"),
                TemperatureFarenheit = 82 }
            };
            if (code == null || code == "")
            {
                return Content("Name cannot be null or empty");
            }
            CityWeather? citycode = cw.Where(temp=>temp.CityUniqueCode == code).FirstOrDefault();

            return View(citycode); 
        }
        [Route("foreach")]

        public IActionResult foreachss()
        {
            List<Person> people = new List<Person>()
        {
            new Person {Name="Ram", DateOfBirth =Convert.ToDateTime("2023-09-09"), PersonGender=Gender.Male},
    new Person {Name="Shaym", DateOfBirth =Convert.ToDateTime("2043-09-09"), PersonGender=Gender.Male},
    new Person {Name="Sita", DateOfBirth =null, PersonGender=Gender.Female}
        };
            //  ViewData["people"] = people;
            //  ViewBag.people = people;
            return View("foreachss", people);
        }
        [Route("details/{name?}")]
        public IActionResult Details(string? name)

        {
            List<Person> person = new List<Person>() {
            new Person {Name="Ram", DateOfBirth =Convert.ToDateTime("2023-09-09"), PersonGender=Gender.Male},
            new Person {Name="Shaym", DateOfBirth =Convert.ToDateTime("2043-09-09"), PersonGender=Gender.Male},
            new Person {Name="Sita", DateOfBirth =null, PersonGender=Gender.Female}
            };
            if (name == null)
            {
                return Content("name cant be null");
            }
            Person? personName = person.Where(temp => temp.Name == name).FirstOrDefault();
            if (personName == null)
            {
                return Content("NOT FOUND");
            }
            return View("Details", personName);
        }
        [Route("personwithproduct")]
        public IActionResult PersonWithProduct()
        {
            Person person = new Person
            { Name = "Ram", DateOfBirth = Convert.ToDateTime("2023-09-09"), PersonGender = Gender.Male };

            Product product = new Product { ProductId = 1, Name = "Laptop" };
            PerosnProductWrapper wrapper = new PerosnProductWrapper
            {
                PersonData = person,
                ProductData = product
            };


            return View("PersonAndProduct", wrapper);
        }
        [Route("home/all-products")]//Shared View Exzmple from shared folder
        public IActionResult All()
        {
            return View();
        }
    }


}
