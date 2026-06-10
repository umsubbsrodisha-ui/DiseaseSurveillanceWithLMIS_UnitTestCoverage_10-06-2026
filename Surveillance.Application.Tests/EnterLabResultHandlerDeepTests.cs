using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Application.DTOs;
using System;
using System.Threading;
using System.Collections.Generic;
using Surveillance.Domain.Entities;

namespace Surveillance.Application.Tests
{
    public class EnterLabResultHandlerDeepTests
    {
        [Fact]
        public async void Handle_ReturnsFalse_WhenEnterLabResultReturnsNull()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            mockRepo.Setup(r => r.EnterLabResultAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Domain.Enums.LabResultStatus>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync((Guid?)null);

            var handler = new EnterLabResultHandler(mockRepo.Object, mockNotif.Object);

            var cmd = new EnterLabResultCommand { CaseRecordLabTestId = Guid.NewGuid(), ResultValue = "V", ResultStatus = Domain.Enums.LabResultStatus.Negative };

            var ok = await handler.Handle(cmd, CancellationToken.None);
            Assert.False(ok);
        }

        [Fact]
        public async void Handle_ReturnsTrue_WhenInfoNull()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            var id = Guid.NewGuid();
            mockRepo.Setup(r => r.EnterLabResultAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Domain.Enums.LabResultStatus>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(id);

            mockRepo.Setup(r => r.GetLabResultNotificationDetailsAsync(It.IsAny<Guid>())).ReturnsAsync((LabResultNotificationDetails?)null);

            var handler = new EnterLabResultHandler(mockRepo.Object, mockNotif.Object);

            var cmd = new EnterLabResultCommand { CaseRecordLabTestId = Guid.NewGuid(), ResultValue = "V", ResultStatus = Domain.Enums.LabResultStatus.Negative };

            var ok = await handler.Handle(cmd, CancellationToken.None);
            Assert.True(ok);
        }

        [Fact]
        public async void Handle_Verified_AllTestsNotVerified_StillReturnsTrue()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            var id = Guid.NewGuid();
            mockRepo.Setup(r => r.EnterLabResultAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Domain.Enums.LabResultStatus>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(id);

            var info = new LabResultNotificationDetails { CaseRecordId = 11, FacilityId = 22 };
            mockRepo.Setup(r => r.GetLabResultNotificationDetailsAsync(It.IsAny<Guid>())).ReturnsAsync(info);

            mockRepo.Setup(r => r.AreAllLabTestsVerifiedForCaseAsync(11)).ReturnsAsync(false);

            var handler = new EnterLabResultHandler(mockRepo.Object, mockNotif.Object);

            var cmd = new EnterLabResultCommand { CaseRecordLabTestId = Guid.NewGuid(), ResultValue = "V", ResultStatus = Domain.Enums.LabResultStatus.Negative, IsVerified = true };

            var ok = await handler.Handle(cmd, CancellationToken.None);
            Assert.True(ok);
        }

        [Fact]
        public async void Handle_Verified_AllTestsVerified_SendsNotifications_PositivePath()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotif = new Mock<INotificationService>();

            var id = Guid.NewGuid();
            mockRepo.Setup(r => r.EnterLabResultAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Domain.Enums.LabResultStatus>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(id);

            var info = new LabResultNotificationDetails { CaseRecordId = 11, FacilityId = 22 };
            mockRepo.Setup(r => r.GetLabResultNotificationDetailsAsync(It.IsAny<Guid>())).ReturnsAsync(info);

            mockRepo.Setup(r => r.AreAllLabTestsVerifiedForCaseAsync(11)).ReturnsAsync(true);
            mockRepo.Setup(r => r.HasAnyPositiveLabResultForCaseAsync(11)).ReturnsAsync(true);

            var handler = new EnterLabResultHandler(mockRepo.Object, mockNotif.Object);

            var cmd = new EnterLabResultCommand { CaseRecordLabTestId = Guid.NewGuid(), ResultValue = "V", ResultStatus = Domain.Enums.LabResultStatus.Positive, IsVerified = true };

            var ok = await handler.Handle(cmd, CancellationToken.None);
            Assert.True(ok);
            mockNotif.Verify(n => n.SendFacilityLabResultNotification(11,22, Domain.Enums.NotificationType.LabResultApproved, id, It.IsAny<string[]>()), Times.Once);
            mockNotif.Verify(n => n.SendSurveillanceLabResultNotification(11, Domain.Enums.NotificationType.ConfirmedPositive, id), Times.Once);
        }
    }
}