using Moq;
using Xunit;
using Surveillance.Application.Features.Samples.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Surveillance.Application.Tests
{
    public class UpdateSampleStatusHandlerTests
    {
        [Fact]
        public async Task Handle_SendsFacilityNotification_OnCollected()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();

            var sampleId = Guid.NewGuid();
            mockRepo.Setup(r => r.UpdateSampleStatusAsync(sampleId, SampleStatus.Collected, It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(true);

            mockRepo.Setup(r => r.GetSampleNotificationDetailsAsync(sampleId))
                .ReturnsAsync(new SampleNotificationDetails { CaseRecordId = 1, FacilityId = 2 });

            var handler = new UpdateSampleStatusHandler(mockRepo.Object, mockNotification.Object);

            var cmd = new UpdateSampleStatusCommand
            {
                SampleId = sampleId,
                NewStatus = SampleStatus.Collected
            };

            var ok = await handler.Handle(cmd, CancellationToken.None);

            Assert.True(ok);
            mockNotification.Verify(n => n.SendFacilityNotification(1, 2, NotificationType.SampleCollected, "MB"), Times.Once);
        }
    }
}