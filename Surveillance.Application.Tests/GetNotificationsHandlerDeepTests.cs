using Moq;
using Xunit;
using Surveillance.Application.Features.Notifications.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Threading;
using System.Collections.Generic;
using System.Security.Principal;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Tests
{
    public class GetNotificationsHandlerDeepTests
    {
        [Fact]
        public async void Handle_ReturnsEmpty_WhenNotAuthenticated()
        {
            var mockRepo = new Mock<IRepository>();
            var mockContext = new Mock<IHttpContextAccessor>();
            mockContext.Setup(c => c.HttpContext).Returns((HttpContext?)null);

            var handler = new GetNotificationsHandler(mockRepo.Object, mockContext.Object);

            var res = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);
            Assert.Empty(res);
        }

        [Fact]
        public async void Handle_ReturnsEmpty_WhenUserIdMissing()
        {
            var mockRepo = new Mock<IRepository>();
            var mockContext = new Mock<IHttpContextAccessor>();
            var identity = new ClaimsIdentity(); // not authenticated
            var principal = new ClaimsPrincipal(identity);
            var httpContext = new DefaultHttpContext();
            httpContext.User = principal;
            mockContext.Setup(c => c.HttpContext).Returns(httpContext);

            var handler = new GetNotificationsHandler(mockRepo.Object, mockContext.Object);

            var res = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);
            Assert.Empty(res);
        }

        [Fact]
        public async void Handle_Authenticated_ReturnsRepoNotifications()
        {
            var mockRepo = new Mock<IRepository>();
            var mockContext = new Mock<IHttpContextAccessor>();

            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "uid") }, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            var httpContext = new DefaultHttpContext();
            httpContext.User = principal;
            mockContext.Setup(c => c.HttpContext).Returns(httpContext);

            mockRepo.Setup(r => r.GetNotificationsForUserAsync("uid")).ReturnsAsync(new List<NotificationDto> { new NotificationDto { Id = 1 } });

            var handler = new GetNotificationsHandler(mockRepo.Object, mockContext.Object);

            var res = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);
            Assert.Single(res);
            Assert.Equal(1, res[0].Id);
        }
    }
}