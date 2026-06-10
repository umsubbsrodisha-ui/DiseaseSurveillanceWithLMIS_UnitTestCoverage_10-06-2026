using Moq;
using Xunit;
using MediatR;
using Surveillance.Application.Features.Cases.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Surveillance.Application.DTOs;
using System;
using Surveillance.Application.Features.Dashboard.Notifications;

namespace Surveillance.Application.Tests
{
    public class CreateCaseHandlerDeepTests
    {
        private CreateCaseCommand GetValidCommand()
        {
            return new CreateCaseCommand
            {
                PatientName = "John Doe",
                Phone = "9123456789",
                DateOfBirth = DateTime.Today.AddYears(-30),
                DiseaseId = 1,
                AddressOfPatient = "Some address, Ward 2",
                OnsetDate = DateTime.Today,
                DateReported = DateTime.Today,
                UserId = "user1",
                FacilityId = 1,
                SymptomIds = new List<int> { 1 },
                SampleTypeIds = new List<int> { 1 },
                LabTestIds = new List<int> { 1 },
                Gender = "M",
                HouseNoOrStreet = "H1",
                Locality = "Local",
                Ward = "2",
                City = "City",
                District = "District",
                State = "State",
                Pincode = "123456"
            };
        }

        [Fact]
        public async Task Handle_ThrowsOnValidationError_MissingPatientName()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var cmd = GetValidCommand();
            cmd.PatientName = "";

            var ex = await Assert.ThrowsAsync<Exception>(() => handler.Handle(cmd, CancellationToken.None));
            Assert.Contains("Patient name is required", ex.Message);
        }

        [Fact]
        public async Task Handle_ThrowsWhenDiseaseNotFound()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetDiseaseByIdAsync(999)).ReturnsAsync((Disease?)null);

            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var cmd = GetValidCommand();
            cmd.DiseaseId = 999;

            var ex = await Assert.ThrowsAsync<Exception>(() => handler.Handle(cmd, CancellationToken.None));
            Assert.Equal("Selected disease was not found.", ex.Message);
        }

        [Fact]
        public async Task Handle_GeocodingAndWardDetection_SetsWardAndReplacesAddress_AndSendsNotifications()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            var disease = new Disease { Id = 1, Name = "D", IsNotifiable = true };
            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1)).ReturnsAsync(disease);

            GeocodingResultDto geo = new() { Success = true, Latitude = 12.3, Longitude = 45.6 };
            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(geo);

            var wardResult = new WardDetectionResultDto { Success = true, WardNo = "10" };
            mockWard.Setup(w => w.DetectWardAsync(12.3, 45.6, It.IsAny<CancellationToken>()))
                .ReturnsAsync(wardResult);

            CaseRecord? captured = null;
            mockRepo.Setup(r => r.AddCaseAsync(It.IsAny<CaseRecord>(), It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<List<int>>()))
                .Callback<CaseRecord, List<int>, List<int>, List<int>>((c, s, st, lt) => { captured = c; c.Id = 500; })
                .ReturnsAsync(() => captured!);

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var cmd = GetValidCommand();
            cmd.AddressOfPatient = "Block A, Ward 2";

            var id = await handler.Handle(cmd, CancellationToken.None);

            Assert.Equal(500, id);
            Assert.NotNull(captured);
            Assert.Equal("10", captured!.Ward);
            Assert.Contains("Ward 10", captured.AddressOfPatient);
            mockNotification.Verify(n => n.SendFacilityNotification(500, cmd.FacilityId, NotificationType.NewCase, It.IsAny<string[]>()) , Times.Once);
            mockNotification.Verify(n => n.SendNotification(500, NotificationType.NewCase), Times.Once);
            mockMediator.Verify(m => m.Publish(It.IsAny<DashboardDataRefreshed>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_GeocodingFails_StillSendsNotificationsWhenDiseaseNotifiable()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            var disease = new Disease { Id = 1, Name = "D", IsNotifiable = true };
            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1)).ReturnsAsync(disease);

            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto { Success = false });

            CaseRecord? captured = null;
            mockRepo.Setup(r => r.AddCaseAsync(It.IsAny<CaseRecord>(), It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<List<int>>()))
                .Callback<CaseRecord, List<int>, List<int>, List<int>>((c, s, st, lt) => { captured = c; c.Id = 600; })
                .ReturnsAsync(() => captured!);

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var cmd = GetValidCommand();

            var id = await handler.Handle(cmd, CancellationToken.None);

            Assert.Equal(600, id);
            mockNotification.Verify(n => n.SendFacilityNotification(600, cmd.FacilityId, NotificationType.NewCase, It.IsAny<string[]>()), Times.Once);
            mockNotification.Verify(n => n.SendNotification(600, NotificationType.NewCase), Times.Once);
        }

        [Fact]
        public async Task Handle_NotificationServiceThrows_ExceptionBubblesUp()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            var disease = new Disease { Id = 1, Name = "D", IsNotifiable = true };
            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1)).ReturnsAsync(disease);

            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto { Success = false });

            mockRepo.Setup(r => r.AddCaseAsync(It.IsAny<CaseRecord>(), It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<List<int>>()))
                .ReturnsAsync((CaseRecord c, List<int> s, List<int> st, List<int> lt) => { c.Id = 700; return c; });

            mockNotification.Setup(n => n.SendFacilityNotification(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<NotificationType>(), It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("duplicate-key"));

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var cmd = GetValidCommand();

            await Assert.ThrowsAsync<Exception>(() => handler.Handle(cmd, CancellationToken.None));
        }
    }
}