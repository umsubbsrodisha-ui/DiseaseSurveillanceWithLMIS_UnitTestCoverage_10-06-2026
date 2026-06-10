using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Moq;
using Surveillance.Application.Features.Dashboard.Notifications;
using Surveillance.Infrastructure.Hubs;
using Surveillance.Infrastructure.Notifications;
using Xunit;

namespace Surveillance.Application.Tests
{
    public class DashboardDataRefreshedHandlerTests
    {
        [Fact]
        public async Task Handle_SendsUpdateToDashboardGroup()
        {
            // Arrange
            var mockClientProxy = new Mock<IClientProxy>();

            var mockClients = new Mock<IHubClients>();
            mockClients.Setup(c => c.Group("Dashboard")).Returns(mockClientProxy.Object);

            var mockHubContext = new Mock<IHubContext<NotificationHub>>();
            mockHubContext.SetupGet(h => h.Clients).Returns(mockClients.Object);

            var handler = new DashboardDataRefreshedHandler(mockHubContext.Object);

            var notification = new DashboardDataRefreshed();

            // Act
            await handler.Handle(notification, CancellationToken.None);

            // Assert
            mockClients.Verify(c => c.Group("Dashboard"), Times.Once);
            mockClientProxy.Verify(p => p.SendCoreAsync("DashboardUpdated", It.IsAny<object[]>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
