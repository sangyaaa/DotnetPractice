
using System.ComponentModel.DataAnnotations;

namespace Classmates.Models;

public class AddStudentsModel
{
    [Required(ErrorMessage = "Full name is required")]
    public String FullName { get; set; }
    
    [Required(ErrorMessage = "Address is required")] 
    public String Address { get; set; }

    [Required(ErrorMessage = "Contact Number is required")]
    public string ContactNum { get; set; }

    [Required(ErrorMessage = "Parent Name is required")]
    public string ParentName { get; set; }

    [Required(ErrorMessage = "Email is required")]
    public string Email { get; set; }


}