using Xunit;
using Moq;
using CrimeReportApp.Services;

namespace Login_ValidUser_ReturnsTrue
{
    public class Tests
    {
        private UserService _userService;
        private Mock<IUserRepository> _mockRepo;

        // xUnit does not use [SetUp]; use constructor instead
        public Tests()
        {
            _mockRepo = new Mock<IUserRepository>();
            _mockRepo.Setup(repo => repo.ValidateUser("testuser", "password"))
                     .Returns(true);
            _userService = new UserService(_mockRepo.Object);
        }

        [Fact] // xUnit test attribute
        public void Login_ValidUser_ReturnsTrue()
        {
            // Act
            var result = _userService.Login("testuser", "password");

            // Assert
            Assert.True(result);
        }
    }
}
