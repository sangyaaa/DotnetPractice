
using System.ComponentModel.DataAnnotations;

namespace Classmates.Models;

public class AddStudentsModel
{

    [Required(ErrorMessage = "First name is required")]
    public String FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Address is required")]
    public String Address { get; set; } = string.Empty;
    [Required(ErrorMessage = "Contact Number is required")]
    public String ContactNum { get; set; } = string.Empty;
    [Required(ErrorMessage = "Parent Name is required")]
    public String PrentName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required")]
    public String Email { get; set; } = string.Empty;


}