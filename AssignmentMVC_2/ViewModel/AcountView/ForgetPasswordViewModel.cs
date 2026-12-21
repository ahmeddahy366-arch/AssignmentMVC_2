using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC_2.ViewModel.AcountView
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = " you should input email")]
        [EmailAddress(ErrorMessage = "Muste be inviled Email")]
        public string Email { get; set; }

    }
}
