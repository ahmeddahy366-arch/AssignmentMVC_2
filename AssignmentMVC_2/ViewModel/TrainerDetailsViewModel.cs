using Assignment_MVC_2.Enm;

namespace AssignmentMVC_2.ViewModel
{
    public class TrainerDetailsViewModel : MemberViewModel
    {
      
        public string Address { get; set; }
        public Speciality Speciality { get; set; } = default!;

        public DateTime DateOfBirth { get; set; }
        public DateOnly HireDate { get; set; }
       
    }

}