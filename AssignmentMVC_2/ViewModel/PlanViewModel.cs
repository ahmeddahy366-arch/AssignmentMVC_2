namespace AssignmentMVC_2.ViewModel
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string NamePlan { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
