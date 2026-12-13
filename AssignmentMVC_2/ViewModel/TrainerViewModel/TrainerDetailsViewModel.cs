using Assignment_MVC_2.Enm;
using AssignmentMVC_2.ViewModel.MemberViewModels;

namespace AssignmentMVC_2.ViewModel.TrainerViewModel
{
    public class TrainerDetailsViewModel : MemberViewModel
    {
      
        public string Address { get; set; }
        public Speciality Speciality { get; set; } = default!;

        public DateTime DateOfBirth { get; set; }
        public DateOnly HireDate { get; set; }
       
    }

}