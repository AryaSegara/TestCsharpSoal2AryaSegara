namespace TestCsharpSoal2AryaSegara.Models
{
    public class TodoRequest
    {
        public class CreateTodoRequest
        {
            public string Title { get; set; }
        }

        public class UpdateTodoRequest
        {
            public string Title { get; set; }
            public bool IsCompleted { get; set; }
        }
    }
}
