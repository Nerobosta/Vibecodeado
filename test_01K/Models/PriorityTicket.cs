namespace test_01K.Models
{
    public class PriorityTicket
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Priority { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}