using WebApplication1.models;
using WebApplication1.Service;
using Xunit;

namespace WebApplication1.Tests
{
    public class UserServiceTests
    {
        [Fact]
        public async Task AddUser_And_GetUserID_ReturnsAddedUser()
        {
            // Arrange (подготовка)
            var service = new UserService();
            var newUser = new User { Name = "Ivan", Age = 25 };

            // Act (действие)
            await service.AddUser(newUser);
            var result = await service.GetUserID(0);

            // Assert (проверка)
            Assert.NotNull(result);
            Assert.Equal("Ivan", result.Name);
            Assert.Equal(25, result.Age);
        }

        [Fact]
        public async Task GetUserID_NonExistentId_ReturnsNull()
        {
            var service = new UserService();

            var result = await service.GetUserID(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task PutUser_ExistingId_UpdatesUser()
        {
            var service = new UserService();
            await service.AddUser(new User { Name = "OldName", Age = 20 });

            var updated = await service.PutUser(0, new User { Name = "NewName", Age = 30 });

            Assert.NotNull(updated);
            Assert.Equal("NewName", updated.Name);
            Assert.Equal(30, updated.Age);
        }

        [Fact]
        public async Task PutUser_NonExistentId_ReturnsNull()
        {
            var service = new UserService();

            var result = await service.PutUser(999, new User { Name = "Test", Age = 18 });

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteUser_ExistingId_RemovesUser()
        {
            var service = new UserService();
            await service.AddUser(new User { Name = "ToDelete", Age = 22 });

            var deleted = await service.DeleteUser(0);
            var afterDelete = await service.GetUserID(0);

            Assert.NotNull(deleted);
            Assert.Null(afterDelete);
        }
    }
}