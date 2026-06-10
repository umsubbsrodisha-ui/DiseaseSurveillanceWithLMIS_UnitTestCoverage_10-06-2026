using Moq;
using Xunit;
using Surveillance.Application.Features.Notifications.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Threading;
using System.Collections.Generic;
using System.Security.Principal;

namespace Surveillance.Application.Tests
{
    public class MarkNotificationsReadHandlerTests
    {
        [Fact]
        public async void Handle_NoUser_DoesNotCallRepository()
        {
            var mockRepo = new Mock<IRepository>();
            var mockContext = new Mock<IHttpContextAccessor>();
            mockContext.Setup(c => c.HttpContext).Returns((HttpContext?)null);

            var handler = new MarkNotificationsReadHandler(mockRepo.Object, mockContext.Object);

            await handler.Handle(new MarkNotificationsReadCommand { NotificationIds = new List<int> { 1, 2 } }, CancellationToken.None);

            mockRepo.Verify(r => r.MarkNotificationsReadForUserAsync(It.IsAny<string>(), It.IsAny<List<int>>()), Times.Never);
        }

        [Fact]
        public async void Handle_AuthenticatedUser_CallsRepository()
        {
            var mockRepo = new Mock<IRepository>();
            var mockContext = new Mock<IHttpContextAccessor>();

            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "testuser-id") }, "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext();
            httpContext.User = principal;

            mockContext.Setup(c => c.HttpContext).Returns(httpContext);

            var handler = new MarkNotificationsReadHandler(mockRepo.Object, mockContext.Object);

            await handler.Handle(new MarkNotificationsReadCommand { NotificationIds = new List<int> { 1, 2 } }, CancellationToken.None);

            mockRepo.Verify(r => r.MarkNotificationsReadForUserAsync(It.IsAny<string>(), It.IsAny<List<int>>()), Times.Once);
        }
    }
}