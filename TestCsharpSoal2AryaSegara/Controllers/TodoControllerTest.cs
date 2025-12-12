using Microsoft.AspNetCore.Mvc;
using Moq;
using TestCsharpSoal2AryaSegara.Models;
using TestCsharpSoal2AryaSegara.Services;
using Xunit;
using static TestCsharpSoal2AryaSegara.Models.TodoRequest;

namespace TestCsharpSoal2AryaSegara.Controllers
{
    public class TodoControllerTest
    {
        private readonly Mock<ITodoService> _mockTodoService;
        private readonly TodoController _controller;

        public TodoControllerTest()
        {
            _mockTodoService = new Mock<ITodoService>();
            _controller = new TodoController(_mockTodoService.Object);
        }

        [Fact]
        public void GetById_ExistingId_ReturnsOk()
        {
            // Arrange
            var todo = new Todo { Id = 1, Title = "Test", IsCompleted = false };
            _mockTodoService.Setup(s => s.GetById(1)).Returns(todo);

            // Act
            var result = _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedTodo = Assert.IsType<Todo>(okResult.Value);
            Assert.Equal(1, returnedTodo.Id);
        }

        [Fact]
        public void GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockTodoService.Setup(s => s.GetById(999)).Returns((Todo?)null);

            // Act
            var result = _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void Create_ValidTodo_ReturnsCreated()
        {
            // Arrange
            var request = new CreateTodoRequest { Title = "New Todo" };
            var todo = new Todo { Id = 1, Title = "New Todo", IsCompleted = false };

            _mockTodoService.Setup(s => s.Create("New Todo")).Returns(todo);

            // Act
            var result = _controller.Create(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, createdResult.StatusCode);
            Assert.Equal("New Todo", ((Todo)createdResult.Value).Title);
        }

        [Fact]
        public void Create_EmptyTitle_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreateTodoRequest { Title = "" };

            // Act
            var result = _controller.Create(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }

        [Fact]
        public void Update_ValidTodo_ReturnsOk()
        {
            // Arrange
            var request = new UpdateTodoRequest { Title = "Updated", IsCompleted = true };
            _mockTodoService.Setup(s => s.Update(1, "Updated", true)).Returns(true);

            // Act
            var result = _controller.Update(1, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public void Update_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var request = new UpdateTodoRequest { Title = "Updated", IsCompleted = true };
            _mockTodoService.Setup(s => s.Update(999, "Updated", true)).Returns(false);

            // Act
            var result = _controller.Update(999, request);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void Delete_ExistingId_ReturnsNoContent()
        {
            // Arrange
            _mockTodoService.Setup(s => s.Delete(1)).Returns(true);

            // Act
            var result = _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Delete_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockTodoService.Setup(s => s.Delete(999)).Returns(false);

            // Act
            var result = _controller.Delete(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
