namespace AssignmentMVC_2.ViewModel
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string Address { get; set; }
        public string DateOfBairth { get; set; }

        public string? PlanName { get; set; }    
        public string? MembershipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }

    }
}
