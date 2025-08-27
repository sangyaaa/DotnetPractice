using Classmates.Models;
using Microsoft.AspNetCore.Mvc;

namespace Classmates.Controllers;

[ApiController]
[Route(template: "api/[controller]")]
public class SixSemesterApiController : ControllerBase
{
    [HttpGet(template:"get-students")]
    public IActionResult GetStudent()
    {
        return Ok(

            new
            {
                Message = "Hello from SixSemester"
            }
            );
    }
    [HttpPost(template:"add-students")]
    public IActionResult AddStudents([FromBody] AddStudentsModel model)
    {
        if (!ModelState.IsValid)
        { 
            return BadRequest(ModelState);
        }
        return Ok(new
        {
            Message = "Student added successfully!",
            Student = new { model.FullName, model.Address }
        });
    }
}
