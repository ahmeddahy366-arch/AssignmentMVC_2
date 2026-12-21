using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC_2.ViewModel
{
    public class ResetPasswordViewModelcs
    {
        
        public string Email { get; set; } = default!;
        public string  Token { get; set; } = default!;
        [Required(ErrorMessage =("New Password is required"))]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]

        public string NewPassword { get; set; } = default!;
        [Required(ErrorMessage = ("New Password is required"))]
        [Compare(nameof(NewPassword), ErrorMessage = ("Confirm Password not match"))]
        [DataType(DataType.Password)]

        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = default!;

    }
}
