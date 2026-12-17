namespace Assignment_MVC_2.Entity
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime ?UpdateAt { get; set; } = null;

    }
}
