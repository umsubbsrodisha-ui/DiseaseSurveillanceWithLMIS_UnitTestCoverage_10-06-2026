using Moq;
using Xunit;
using Surveillance.Application.Features.Samples.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Application.DTOs;
using System;
using System.Threading;
using Surveillance.Domain.Entities;

namespace Surveillance.Application.Tests
{
    public class UpdateSampleStatusHandlerDeepTests
    {
        [Fact]
        public async void Handle_ReturnsFalse_WhenUpdateFails()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            mockRepo.Setup(r => r.UpdateSampleStatusAsync(It.IsAny<Guid>(), It.IsAny<Domain.Enums.SampleStatus>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(false);

            var handler = new UpdateSampleStatusHandler(mockRepo.Object, mockNotif.Object);

            var ok = await handler.Handle(new UpdateSampleStatusCommand { SampleId = Guid.NewGuid(), NewStatus = Domain.Enums.SampleStatus.Collected }, CancellationToken.None);
            Assert.False(ok);
        }

        [Fact]
        public async void Handle_NoInfo_ReturnsTrue()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            mockRepo.Setup(r => r.UpdateSampleStatusAsync(It.IsAny<Guid>(), It.IsAny<Domain.Enums.SampleStatus>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(true);

            mockRepo.Setup(r => r.GetSampleNotificationDetailsAsync(It.IsAny<Guid>())).ReturnsAsync((SampleNotificationDetails?)null);

            var handler = new UpdateSampleStatusHandler(mockRepo.Object, mockNotif.Object);

            var ok = await handler.Handle(new UpdateSampleStatusCommand { SampleId = Guid.NewGuid(), NewStatus = Domain.Enums.SampleStatus.Collected }, CancellationToken.None);
            Assert.True(ok);
        }

        [Theory]
        [InlineData(Domain.Enums.SampleStatus.Collected)]
        [InlineData(Domain.Enums.SampleStatus.Dispatched)]
        [InlineData(Domain.Enums.SampleStatus.Received)]
        [InlineData(Domain.Enums.SampleStatus.Processing)]
        [InlineData(Domain.Enums.SampleStatus.Rejected)]
        public async void Handle_SendsFacilityNotification_ForAllStatuses(Domain.Enums.SampleStatus status)
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            mockRepo.Setup(r => r.UpdateSampleStatusAsync(It.IsAny<Guid>(), status, It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(true);

            mockRepo.Setup(r => r.GetSampleNotificationDetailsAsync(It.IsAny<Guid>())).ReturnsAsync(new SampleNotificationDetails { CaseRecordId = 10, FacilityId = 20 });

            var handler = new UpdateSampleStatusHandler(mockRepo.Object, mockNotif.Object);

            var ok = await handler.Handle(new UpdateSampleStatusCommand { SampleId = Guid.NewGuid(), NewStatus = status }, CancellationToken.None);
            Assert.True(ok);
            mockNotif.Verify(n => n.SendFacilityNotification(10, 20, It.IsAny<Domain.Enums.NotificationType>(), It.IsAny<string[]>()), Times.Once);
        }
    }
}