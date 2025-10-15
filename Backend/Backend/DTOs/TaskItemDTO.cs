namespace Backend.DTOs
{
    public class TaskItemDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
    }
}
