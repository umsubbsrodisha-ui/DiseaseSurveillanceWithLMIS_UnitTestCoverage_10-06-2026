using Moq;
using Xunit;
using Surveillance.Application.Features.Cases.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System.Collections.Generic;
using Surveillance.Application.DTOs;
using System;

namespace Surveillance.Application.Tests
{
    public class GetCaseByIdHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsCaseDetails_WhenCaseExists()
        {
            var mockRepo = new Mock<IRepository>();

            var caseRecord = new CaseRecordDetails
            {
                Id = 1,
                PatientName = "P",
                Phone = "9123456789",
                DiseaseName = "D",
                AddressOfPatient = "A",
                OnsetDate = DateTime.UtcNow.Date,
                DateReported = DateTime.UtcNow.Date,
                CreatedDate = DateTime.UtcNow,
                IsCommunicable = true,
                Status = Surveillance.Domain.Enums.CaseStatus.Suspected,
                FacilityId = 2,
                FacilityName = "F",
                UserId = "u",
                CreatedByName = "Creator",
                Symptoms = new List<string>{ "S1" },
                Gender = "M",
                HouseNoOrStreet = "H",
                Locality = "L",
                Ward = "1",
                City = "C",
                District = "D",
                State = "S",
                Pincode = "123456",
                Latitude = 12.3,
                Longitude = 45.6,
                Samples = new List<CaseSampleDetails>(),
                LabTests = new List<CaseLabTestDetails>()
            };

            mockRepo.Setup(r => r.GetCaseByIdAsync(1)).ReturnsAsync(caseRecord);

            var handler = new GetCaseByIdHandler(mockRepo.Object);
            var query = new GetCaseByIdQuery { Id = 1 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("P", result.PatientName);
            Assert.Equal("D", result.DiseaseName);
            Assert.Equal("F", result.FacilityName);
        }
    }
}