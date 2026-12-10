using Assignment_MVC_2.Enm;

namespace AssignmentMVC_2.ViewModel
{
    public class TrainerViewModel: MemberViewModel
    {
        public string Address { get; set; }
        public Speciality Speciality { get; set; } = default!;

    }
}
