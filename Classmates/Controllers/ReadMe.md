

using Classmates.Models;
using Microsoft.AspNetCore.Mvc;

namespace Classmates.Controllers;

public class SemesterSixController : Controller
{


    public IActionResult AddStudents()
    {
        return View();
    }
    
    
    public IActionResult AddStudentsASP()
    {
        return View(new AddStudentsModel());
    }

    
    [HttpPost]
    public IActionResult AddStudents(AddStudentsModel model)
    {
        // Save student logic here
        Console.WriteLine($"Student added: {model.FullName}");
        
        ViewBag.Message = "Student added successfully!";
        // ✅ Correct - passes model instance
        return View(new AddStudentsModel());

    }
    
    
    [HttpPost]
    public IActionResult AddStudentsASP(AddStudentsModel model)
    {
        // Save student logic here
        Console.WriteLine($"Student added: {model.FullName}");
        
        ViewBag.Message = "Student added successfully! using Model";
        // ✅ Correct - passes model instance
        return View(new AddStudentsModel());

    }

}