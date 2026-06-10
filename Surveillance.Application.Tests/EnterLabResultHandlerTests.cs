using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Surveillance.Application.Tests
{
    public class EnterLabResultHandlerTests
    {
        [Fact]
        public async Task Handle_SendsNotifications_WhenAllTestsVerified()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();

            var labResultId = Guid.NewGuid();
            mockRepo.Setup(r => r.EnterLabResultAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<LabResultStatus>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(labResultId);

            mockRepo.Setup(r => r.GetLabResultNotificationDetailsAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new LabResultNotificationDetails { CaseRecordLabTestId = Guid.NewGuid(), CaseRecordId = 1, FacilityId = 2 });

            mockRepo.Setup(r => r.AreAllLabTestsVerifiedForCaseAsync(1)).ReturnsAsync(true);
            mockRepo.Setup(r => r.HasAnyPositiveLabResultForCaseAsync(1)).ReturnsAsync(true);

            var handler = new EnterLabResultHandler(mockRepo.Object, mockNotification.Object);

            var cmd = new EnterLabResultCommand
            {
                CaseRecordLabTestId = Guid.NewGuid(),
                ResultValue = "POS",
                ResultStatus = LabResultStatus.Positive,
                IsVerified = true
            };

            var ok = await handler.Handle(cmd, CancellationToken.None);

            Assert.True(ok);
            mockNotification.Verify(n => n.SendFacilityLabResultNotification(1, 2, NotificationType.LabResultApproved, labResultId, "MO"), Times.Once);
            mockNotification.Verify(n => n.SendSurveillanceLabResultNotification(1, NotificationType.ConfirmedPositive, labResultId), Times.Once);
        }
    }
}