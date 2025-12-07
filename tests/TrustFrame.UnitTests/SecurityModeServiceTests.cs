using Moq;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Security.Services;
using Xunit;

namespace TrustFrame.UnitTests
{
    public class SecurityModeServiceTests
    {
        [Fact]
        public void GetMode_ShouldReturnSecureModeByDefault()
        {
            // Arrange
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var securityModeService = new SecurityModeService(mockUnitOfWork.Object);

            // Act
            var mode = securityModeService.GetMode(VulnerabilityType.A01_BrokenAccessControl);

            // Assert
            Assert.Equal(SecurityMode.Secure, mode);
        }
    }
}
