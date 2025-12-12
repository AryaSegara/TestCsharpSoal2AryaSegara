using TestCsharpSoal2AryaSegara.Models;

namespace TestCsharpSoal2AryaSegara.Services
{
    public interface ITodoService
    {
        List<Todo> GetAll();
        Todo? GetById(int id);
        Todo Create(string title);
        bool Update(int id, string title, bool isCompleted);
        bool Delete(int id);
    }

    public class TodoService : ITodoService
    {

        private readonly List<Todo> _todos = new();
        private int _idCounter = 1;

        public List<Todo> GetAll()
        {
            return _todos;
        }

        public Todo? GetById(int id)
        {
            return _todos.FirstOrDefault(t => t.Id == id);
        }

        public Todo Create(string title)
        {
            var todo = new Todo
            {
                Id = _idCounter++,
                Title = title,
                IsCompleted = false
            };

            _todos.Add(todo);
            return todo;
        }

        public bool Update(int id, string title, bool isCompleted)
        {
            var todo = GetById(id);
            if (todo == null) return false;

            todo.Title = title;
            todo.IsCompleted = isCompleted;
            return true;
        }

        public bool Delete(int id)
        {
            var todo = GetById(id);
            if (todo == null) return false;

            _todos.Remove(todo);
            return true;
        }
    }
}
