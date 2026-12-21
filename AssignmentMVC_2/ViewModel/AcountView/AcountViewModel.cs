using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC_2.ViewModel.AcountView
{
    public class AccountViewModel
    {
        [Required(ErrorMessage = " you should input email")]
        [EmailAddress(ErrorMessage = "Muste be inviled Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = " you should input passord")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display (Name ="Rrember Me")]
        public bool  RememberME { get; set; }
    }
}
