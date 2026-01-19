namespace TodoApi.DTOs
{
    public class CreateTodoItemDto
    {
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
    }
}
