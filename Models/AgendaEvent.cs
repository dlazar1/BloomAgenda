namespace BloomAgenda.Models
{
    public class AgendaEvent
    {
        public int Id { get; set; }
        
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string? Description { get; set; }
        public string UserId { get; set; } = string.Empty;
    }

}
