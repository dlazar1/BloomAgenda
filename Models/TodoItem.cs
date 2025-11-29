

using System.Runtime.CompilerServices;

namespace BloomAgenda.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsDone { get; set; }
        public string UserId { get; set; } = string.Empty;
    }

}
