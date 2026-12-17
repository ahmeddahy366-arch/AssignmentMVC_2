using Assignment_MVC_2.Enm;
using AssignmentMVC_2.ViewModel.MemberViewModels;

namespace AssignmentMVC_2.ViewModel.TrainerViewModel
{
    public class TrainerToUpdateViewModel: CreateMemberViewModel
    {
        public int id { get; set; }
        public Speciality Speciality { get; set; }
      
    }
}
