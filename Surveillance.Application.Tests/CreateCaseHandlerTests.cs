using MediatR;
using Moq;
using Surveillance.Application.DTOs;
using Surveillance.Application.Features.Cases.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Surveillance.Application.Tests
{
    public class CreateCaseHandlerTests
    {

        private static CreateCaseCommand ValidCommand() => new()
        {
            PatientName = "John Doe",
            Phone = "9123456789",
            DateOfBirth = System.DateTime.Today.AddYears(-30),
            DiseaseId = 1,
            AddressOfPatient = "Some address Ward 1",
            OnsetDate = System.DateTime.Today,
            DateReported = System.DateTime.Today,
            UserId = "user1",
            FacilityId = 1,
            SymptomIds = new List<int> { 1 },
            SampleTypeIds = new List<int> { 1 },
            LabTestIds = new List<int> { 1 },
            Gender = "M",
            HouseNoOrStreet = "H1",
            Locality = "Local",
            Ward = "1",
            City = "City",
            District = "District",
            State = "State",
            Pincode = "123456"
        };

        public static IEnumerable<object[]> InvalidCommandCases()
        {
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.PatientName = new string('A', 101)), "Patient name cannot exceed 100 characters." };

            yield return new object[] { (Action<CreateCaseCommand>)(c => c.DiseaseId = 0), "Please select a disease." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.AddressOfPatient = ""), "Patient address is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.AddressOfPatient = new string('A', 301)), "Address cannot exceed 300 characters." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.OnsetDate = DateTime.Today.AddDays(1)), "Symptom start date cannot be in the future." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.DateReported = DateTime.Today.AddDays(1)), "Date reported cannot be in the future." };

            yield return new object[] { (Action<CreateCaseCommand>)(c => c.FacilityId = 0), "Facility is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.UserId = ""), "User is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.SymptomIds = new List<int>()), "Please select at least one symptom." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.SymptomIds = null!), "Please select at least one symptom." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.SampleTypeIds = new List<int>()), "Please select at least one sample type." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.SampleTypeIds = null!), "Please select at least one sample type." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.LabTestIds = new List<int>()), "Please select at least one lab test." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.LabTestIds = null!), "Please select at least one lab test." };

            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Gender = ""), "Gender is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.HouseNoOrStreet = ""), "House / Street is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.HouseNoOrStreet = new string('A', 151)), "House / Street cannot exceed 150 characters." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Locality = ""), "Locality is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Locality = new string('A', 101)), "Locality cannot exceed 100 characters." };

            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Ward = ""), "Ward is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Ward = "abc"), "Ward must be a number." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Ward = "0"), "Ward must be between 1 and 67." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Ward = "68"), "Ward must be between 1 and 67." };

            yield return new object[] { (Action<CreateCaseCommand>)(c => c.City = ""), "City is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.City = new string('A', 101)), "City cannot exceed 100 characters." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.District = ""), "District is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.District = new string('A', 101)), "District cannot exceed 100 characters." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.State = ""), "State is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.State = new string('A', 101)), "State cannot exceed 100 characters." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Pincode = ""), "Pincode is required." };
            yield return new object[] { (Action<CreateCaseCommand>)(c => c.Pincode = "12345"), "Enter valid 6-digit pincode." };
            yield return new object[]
{
    (Action<CreateCaseCommand>)(c => c.Phone = ""),
    "Phone number is required."
};
        }

        [Theory]
        [MemberData(nameof(InvalidCommandCases))]
        public async Task Handle_ThrowsValidationException_ForInvalidCommand(
            Action<CreateCaseCommand> mutate,
            string expectedMessage)
        {
            var command = ValidCommand();
            mutate(command);

            var handler = new CreateCaseHandler(
                Mock.Of<IRepository>(),
                Mock.Of<INotificationService>(),
                Mock.Of<IMediator>(),
                Mock.Of<IGeocodingService>(),
                Mock.Of<IWardBoundaryService>());

            var ex = await Assert.ThrowsAsync<Exception>(() =>
                handler.Handle(command, CancellationToken.None));

            Assert.Equal(expectedMessage, ex.Message);
        }



        [Fact]
        public async Task Handle_DoesNotSendNotifications_WhenDiseaseIsNotNotifiable()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1))
                .ReturnsAsync(new Disease { Id = 1, Name = "Diabetes", IsNotifiable = false });

            mockRepo.Setup(r => r.AddCaseAsync(
                    It.IsAny<CaseRecord>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>()))
                .ReturnsAsync((CaseRecord c, List<int> s, List<int> st, List<int> lt) =>
                {
                    c.Id = 200;
                    return c;
                });

            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto { Success = false });

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var id = await handler.Handle(ValidCommand(), CancellationToken.None);

            Assert.Equal(200, id);

            mockNotification.Verify(n => n.SendFacilityNotification(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<NotificationType>(),
                It.IsAny<string[]>()), Times.Never);

            mockNotification.Verify(n => n.SendNotification(
                It.IsAny<int>(),
                It.IsAny<NotificationType>()), Times.Never);
        }

        [Fact]
        public async Task Handle_UsesDetectedWard_WhenGeocodingAndWardDetectionSucceed()
        {
            CaseRecord? savedCase = null;

            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1))
                .ReturnsAsync(new Disease { Id = 1, Name = "Dengue", IsNotifiable = true });

            mockRepo.Setup(r => r.AddCaseAsync(
                    It.IsAny<CaseRecord>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>()))
                .ReturnsAsync((CaseRecord c, List<int> s, List<int> st, List<int> lt) =>
                {
                    c.Id = 300;
                    savedCase = c;
                    return c;
                });

            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto
                {
                    Success = true,
                    Latitude = 20.30,
                    Longitude = 85.80
                });

            mockWard.Setup(w => w.DetectWardAsync(20.30, 85.80, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WardDetectionResultDto
                {
                    Success = true,
                    WardNo = "10"
                });

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var command = ValidCommand();

            await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(savedCase);
            Assert.Equal("10", savedCase!.Ward);
            Assert.Equal(20.30, savedCase.Latitude);
            Assert.Equal(85.80, savedCase.Longitude);
            Assert.Contains("Ward 10", savedCase.AddressOfPatient);
        }

        [Fact]
        public async Task Handle_DoesNotDetectWard_WhenGeocodingFails()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1))
                .ReturnsAsync(new Disease { Id = 1, Name = "Dengue", IsNotifiable = true });

            mockRepo.Setup(r => r.AddCaseAsync(
                    It.IsAny<CaseRecord>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>()))
                .ReturnsAsync((CaseRecord c, List<int> s, List<int> st, List<int> lt) =>
                {
                    c.Id = 400;
                    return c;
                });

            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto { Success = false });

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            await handler.Handle(ValidCommand(), CancellationToken.None);

            mockGeo.Verify(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(4));

            mockWard.Verify(w => w.DetectWardAsync(
                It.IsAny<double>(),
                It.IsAny<double>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_TriesSecondAddress_WhenFirstGeocodingAttemptFails()
        {
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1))
                .ReturnsAsync(new Disease { Id = 1, Name = "Dengue", IsNotifiable = true });

            mockRepo.Setup(r => r.AddCaseAsync(
                    It.IsAny<CaseRecord>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<int>>()))
                .ReturnsAsync((CaseRecord c, List<int> s, List<int> st, List<int> lt) =>
                {
                    c.Id = 500;
                    return c;
                });

            mockGeo.SetupSequence(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto { Success = false })
                .ReturnsAsync(new GeocodingResultDto
                {
                    Success = true,
                    Latitude = 20.30,
                    Longitude = 85.80
                });

            mockWard.Setup(w => w.DetectWardAsync(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WardDetectionResultDto { Success = false });

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            await handler.Handle(ValidCommand(), CancellationToken.None);

            mockGeo.Verify(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        }




        [Fact]
        public async Task Handle_CreatesCaseAndSendsNotifications_WhenDiseaseIsNotifiable()
        {
            // Arrange
            var mockRepo = new Mock<IRepository>();
            var mockNotification = new Mock<INotificationService>();
            var mockMediator = new Mock<IMediator>();
            var mockGeo = new Mock<IGeocodingService>();
            var mockWard = new Mock<IWardBoundaryService>();

            var disease = new Disease { Id = 1, Name = "TestDisease", IsNotifiable = true };
            mockRepo.Setup(r => r.GetDiseaseByIdAsync(1)).ReturnsAsync(disease);

            mockRepo.Setup(r => r.AddCaseAsync(It.IsAny<CaseRecord>(), It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<List<int>>()))
                .ReturnsAsync((CaseRecord c, List<int> s, List<int> st, List<int> lt) => { c.Id = 123; return c; });

            mockGeo.Setup(g => g.GeocodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeocodingResultDto { Success = false });

            var handler = new CreateCaseHandler(
                mockRepo.Object,
                mockNotification.Object,
                mockMediator.Object,
                mockGeo.Object,
                mockWard.Object);

            var command = new CreateCaseCommand
            {
                PatientName = "John Doe",
                Phone = "9123456789",
                DateOfBirth = System.DateTime.Today.AddYears(-30),
                DiseaseId = 1,
                AddressOfPatient = "Some address",
                OnsetDate = System.DateTime.Today,
                DateReported = System.DateTime.Today,
                UserId = "user1",
                FacilityId = 1,
                SymptomIds = new List<int> { 1 },
                SampleTypeIds = new List<int> { 1 },
                LabTestIds = new List<int> { 1 },
                Gender = "M",
                HouseNoOrStreet = "H1",
                Locality = "Local",
                Ward = "1",
                City = "City",
                District = "District",
                State = "State",
                Pincode = "123456"
            };

            // Act
            var id = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(123, id);
            mockNotification.Verify(n => n.SendFacilityNotification(123, 1, NotificationType.NewCase, It.IsAny<string[]>()), Times.Once);
            mockNotification.Verify(n => n.SendNotification(123, NotificationType.NewCase), Times.Once);
        }
    }
}
