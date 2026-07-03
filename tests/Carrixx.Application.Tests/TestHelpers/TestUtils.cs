using Carrixx.Application.Common.Interfaces;
using Moq;

namespace Carrixx.Application.Tests.TestHelpers;

public static class TestUtils
{
    public static Mock<ICurrentUserService> CreateCurrentUserService(
        Guid? userId = null,
        string? email = null,
        string? role = null,
        bool isAuthenticated = true)
    {
        var mock = new Mock<ICurrentUserService>();
        mock.Setup(x => x.UserId).Returns(userId ?? Guid.NewGuid());
        mock.Setup(x => x.Email).Returns(email ?? "test@example.com");
        mock.Setup(x => x.Role).Returns(role ?? "Admin");
        mock.Setup(x => x.IsAuthenticated).Returns(isAuthenticated);
        mock.Setup(x => x.IsInRole(It.IsAny<string>()))
            .Returns((string r) => r == role);

        return mock;
    }

    public static Mock<IUnitOfWork> CreateUnitOfWork()
    {
        var mock = new Mock<IUnitOfWork>();
        mock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        return mock;
    }
}