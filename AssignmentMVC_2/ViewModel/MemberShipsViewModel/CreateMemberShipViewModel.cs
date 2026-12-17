using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC_2.ViewModel.MemberShipsViewModel
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage ="You chosse one Select")]
        [Display(Name = "Member")]

        public int MemberId { get; set; }
        [Required(ErrorMessage = "You chosse one Select")]
        [Display(Name = " Plan")]

        public int PlanId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name ="Start Date")]
        public DateTime? StartDate { get; set; }

    }
}

