using Microsoft.EntityFrameworkCore;
using TrustFrame.Infrastructure.Data;
using Xunit;

namespace TrustFrame.IntegrationTests
{
    public class DatabaseConnectionTests
    {
        [Fact]
        public async Task CanConnectToDatabase()
        {
            // Arrange
            var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite("Data Source=test.db")
                .Options;

            await using var context = new ApplicationDbContext(dbContextOptions);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            // Act & Assert
            Assert.True(await context.Database.CanConnectAsync());
        }
    }
}
