using Moq;
using Xunit;
using Surveillance.Application.Features.Cases.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System.Threading;
using System;
using System.Threading.Tasks;
using MediatR;
using Surveillance.Application.Features.Dashboard.Notifications;

namespace Surveillance.Application.Tests
{
    public class UpdateCaseStatusHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsFalse_WhenCaseNotFound()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();

            mockRepo.Setup(r => r.GetCaseById_ForUpdateAsync(1)).ReturnsAsync((CaseRecord?)null);

            var handler = new UpdateCaseStatusHandler(mockRepo.Object, mockNotif.Object, mockMediator.Object);
            var cmd = new UpdateCaseStatusCommand { Id = 1, NewStatus = CaseStatus.Confirmed };

            var ok = await handler.Handle(cmd, CancellationToken.None);

            Assert.False(ok);
        }

        [Fact]
        public async Task Handle_UpdatesAndSendsNotification_OnConfirmed()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();

            var cr = new CaseRecord { Id = 2, Status = CaseStatus.Suspected };
            mockRepo.Setup(r => r.GetCaseById_ForUpdateAsync(2)).ReturnsAsync(cr);
            mockRepo.Setup(r => r.UpdateCaseAsync(It.IsAny<CaseRecord>())).Returns(Task.CompletedTask);

            var handler = new UpdateCaseStatusHandler(mockRepo.Object, mockNotif.Object, mockMediator.Object);
            var cmd = new UpdateCaseStatusCommand { Id = 2, NewStatus = CaseStatus.Confirmed };

            var ok = await handler.Handle(cmd, CancellationToken.None);

            Assert.True(ok);
            mockNotif.Verify(n => n.SendNotification(2, NotificationType.ConfirmedPositive), Times.Once);
            mockMediator.Verify(m => m.Publish(It.IsAny<DashboardDataRefreshed>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}