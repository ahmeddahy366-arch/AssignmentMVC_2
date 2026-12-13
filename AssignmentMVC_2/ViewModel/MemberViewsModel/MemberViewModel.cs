using Assignment_MVC_2.Enm;

namespace AssignmentMVC_2.ViewModel.MemberViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name  { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Gender Gender { get; set; }
    }
}
