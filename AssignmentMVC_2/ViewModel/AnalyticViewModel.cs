namespace AssignmentMVC_2.ViewModel
{
    public class AnalyticViewModel
    {
        public int TotalMember { get; set; }
        public int MemberActive { get; set; }
        public int TotalTrainer { get; set; }
        public int ActivePlan { get; set; }
        public int SessionUpcoiming { get; set; }
        public int SessionCompleted { get; set; }
        public int SessionOngoing { get; set; }
        public int TotalSession    => SessionUpcoiming + SessionCompleted + SessionOngoing;
        public int ActiveMemberPercenting => TotalMember==0 ?0:(int) Math.Round(MemberActive * 100.0 / TotalMember);


    }
}
