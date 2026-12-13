using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC_2.ViewModel.PlanViewModel
{
    public class EditPlanViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="The Name Faild is Required")]
        [Display(Name ="Name")]
        public string NamePlan { get; set; }
        [Required(ErrorMessage = "The Description Faild is Required")]
        [StringLength(200,MinimumLength =10,ErrorMessage =("Mest be the description between 10 and 200 characters long"))]
        public string Description { get; set; }
        [Required(ErrorMessage = "The DurationDays Faild is required ")]
        [Range(1,365)]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "The Price Faild is required")]
        [Range(100,1000,ErrorMessage ="the price musted be 100 between ")]
        public decimal Price { get; set; }
       
    }
}
