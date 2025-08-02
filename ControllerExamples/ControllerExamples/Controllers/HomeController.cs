using ControllerExamples.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Nodes;

namespace ControllerExamples.Controllers
{

    public class HomeController : Controller
    {
        [Route("sayhello")]
        public string method1()
        {
            return "Hello, World!";
        }

        [Route("person")]
        public JsonResult Person()
        {
            Person person = new Person()
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                Age = 30
            };
            return Json(person);
        }

        [Route("file-download")]
        public VirtualFileResult filedownload()
        {
         //   return new VirtualFileResult("/Liscence Syllabus.pdf", "application/pdf");
            return File("/Liscence Syllabus.pdf", "application/pdf");

        }

        [Route("file-download2")]
        public PhysicalFileResult filedownload2()
        {
            return new PhysicalFileResult(@"c:\Users\LENOVO\Desktop\2nd sets.pdf", "application/pdf");
        }

        [Route("file-download3")]
        public FileContentResult filedownload3()
        {
            byte[] bytes = System.IO.File.ReadAllBytes(@"c:\Users\LENOVO\Desktop\2nd sets.pdf"); // Corrected type to byte[]  
            return File(bytes, "application/pdf"); // Corrected usage of File method  
        }
    }

}
// Error 1: 
// 'File.readAllBytes' should be 'System.IO.File.ReadAllBytes' (C# is case-sensitive and the correct method is 'ReadAllBytes' with capital 'R').

// Error 2: 
// 'new FileContentResult(@"c:\Users\LENOVO\Desktop\2nd sets.pdf", "application/pdf")' expects a byte[] as the first argument, not a string. 
// You should read the file into a byte array and pass that as the first argument.
