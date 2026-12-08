using Microsoft.AspNetCore.Mvc;
using WebApplication1.Controllers;
using WebApplication1.models;
using WebApplication1.Service;
using Xunit;

namespace WebApplication1.Tests
{
    public class UserControllerTests
    {
        [Fact]
        public async Task Post_ValidUser_Returns201StatusCode()
        {
            // Arrange
            var service = new UserService();
            var controller = new UserController(service);
            var user = new User { Name = "Anna", Age = 21 };

            // Act
            var result = await controller.Post(user);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, statusResult.StatusCode);
            var returnedUser = Assert.IsType<User>(statusResult.Value);
            Assert.Equal("Anna", returnedUser.Name);
        }

        [Fact]
        public async Task GetId_ExistingUser_ReturnsOk200()
        {
            var service = new UserService();
            await service.AddUser(new User { Name = "Oleg", Age = 28 });
            var controller = new UserController(service);

            var result = await controller.GetId(0);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var user = Assert.IsType<User>(okResult.Value);
            Assert.Equal("Oleg", user.Name);
        }

        [Fact]
        public async Task GetId_NonExistentUser_ReturnsNotFound404()
        {
            var service = new UserService();
            var controller = new UserController(service);

            var result = await controller.GetId(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_NonExistentUser_ReturnsNotFound404()
        {
            var service = new UserService();
            var controller = new UserController(service);

            var result = await controller.Put(999, new User { Name = "Ghost", Age = 40 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ExistingUser_ReturnsNoContent204()
        {
            var service = new UserService();
            await service.AddUser(new User { Name = "Max", Age = 19 });
            var controller = new UserController(service);

            var result = await controller.Delete(0);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_NonExistentUser_ReturnsNotFound404()
        {
            var service = new UserService();
            var controller = new UserController(service);

            var result = await controller.Delete(999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}