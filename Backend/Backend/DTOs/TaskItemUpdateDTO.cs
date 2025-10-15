namespace Backend.DTOs
{
    public class TaskItemUpdateDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
    }
}
