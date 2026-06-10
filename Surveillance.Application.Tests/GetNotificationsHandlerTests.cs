using Moq;
using Xunit;
using Surveillance.Application.Features.Notifications.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Tests
{
    public class GetNotificationsHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsEmpty_WhenUserNotAuthenticated()
        {
            var mockRepo = new Mock<IRepository>();
            var httpContext = new DefaultHttpContext();
            var accessor = new Mock<IHttpContextAccessor>();
            accessor.Setup(a => a.HttpContext).Returns(httpContext);

            var handler = new GetNotificationsHandler(mockRepo.Object, accessor.Object);

            var result = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async void Handle_ReturnsNotifications_WhenAuthenticated()
        {
            var mockRepo = new Mock<IRepository>();
            var httpContext = new DefaultHttpContext();
            var claims = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "u1") }, "TestAuth"));
            httpContext.User = claims;
            var accessor = new Mock<IHttpContextAccessor>();
            accessor.Setup(a => a.HttpContext).Returns(httpContext);

            mockRepo.Setup(r => r.GetNotificationsForUserAsync("u1"))
                .ReturnsAsync(new List<NotificationDto> { new NotificationDto { Id = 1, DiseaseName = "D1" } });

            var handler = new GetNotificationsHandler(mockRepo.Object, accessor.Object);

            var result = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
        }
    }
}