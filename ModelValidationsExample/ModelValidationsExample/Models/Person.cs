using ModelValidationsExample.CustomValidators;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ModelValidationsExample.Models
{
    public class Person : IValidatableObject
    {
        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name ="Person Name")]
        [StringLength(40, MinimumLength =3, ErrorMessage ="{0} shound be between {2} and {1} characters long")]
        [RegularExpression("^[A-Za-z .]$",ErrorMessage = "{0} should contain only alphabets, spaces, and dots.")]

        public string? PersonName { get; set; }
        
        [EmailAddress(ErrorMessage = "{0} is not a valid email address.")]
        
        public string? Email { get; set; }

        [Display(Name = "Phone number")]
        [Phone(ErrorMessage = "{0} is not a valid phone number.")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Compare("Password", ErrorMessage = "The {0} and {1} do not match.")]
        [Display(Name= "Re-enter Password")]
        public string? ConfirmPassword { get; set; }

        [Range(100, 1000, ErrorMessage = "{0} should be between {1} and {2}")]
        public string? Price { get; set; }

        [MinimumYearValidator(3000)]
        public DateTime? DateOfBirth { get; set; }

        public DateTime FromDate { get; set; }

        [DateRangeValidator("FromDate" , ErrorMessage = "'From Date' should be older than or equal to 'To Date'")]
        public DateTime ToDate { get; set; }

        public int? age { get; set; }

        public List<string?> Tags { get; set; } = new List<string?>();

        public override string ToString()
        {
            return $"Person object-Person name:{PersonName}, Emial:{Email}, Phone:{Phone}, Password:{Password}, ConfirmPassword:{ConfirmPassword}," +
                $"Price:{Price}";
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(DateOfBirth.HasValue==false && age.HasValue==false)
            {
                //YIELD is used to return a sequence of(MULTIPLE) values one at a time, allowing for deferred execution.
                yield return new ValidationResult("Either Date of Birth or Age should be provided.", new string[] { nameof(DateOfBirth), nameof(age) });
            }
        }
    }
}
