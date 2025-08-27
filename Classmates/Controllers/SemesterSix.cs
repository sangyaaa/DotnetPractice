using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;
using Classmates.Models;



namespace Classmates.Controllers
{
    public class SemesterSixController : Controller
    {

        // Returns the view or result
        public IActionResult AddStudents()
        {
            return View();
        }

        public IActionResult AddStudentsPage()
        {
            return View(new AddStudentsModel());
        }
        
        
        [HttpPost]
        public IActionResult AddStudentsPage(AddStudentsModel model)
        {
            
            if (ModelState.IsValid)
            {
                // Process the data (save to database, etc.)
                Console.WriteLine("Getting values from User");
                Console.WriteLine(model.FullName);
                Console.WriteLine(model.Address);
                Console.WriteLine(model.ContactNum);
                Console.WriteLine(model.ParentName);
                Console.WriteLine(model.Email);


                ViewBag.Message = "Student added successfully!"; // Add this line
                
                // Clear ModelState to prevent old values from being reused
                ModelState.Clear();
                
                // Clear the form by returning a new model
                return View(new AddStudentsModel());
                
            }
            return View(model);
            

        }
        
    }
}

