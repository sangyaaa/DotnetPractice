// Models/Student.cs
using System.ComponentModel.DataAnnotations;

namespace Classmates.Models
{
    public class Student
    {
        // Primary key for database 
        public int Id { get; set; }
     
        
            /* 4. Data Annotations
       These are attributes above the properties that add 
       validation rules
       and display formatting, and database mapping.
       FirstName property: */
        // First Name with validation
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string Name { get; set; } = string.Empty;
        
        // string.Empty → Initializes the property with an
        // empty string instead of null.
        
    }
}