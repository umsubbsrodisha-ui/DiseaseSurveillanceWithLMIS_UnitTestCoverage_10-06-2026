using Moq;
using Xunit;
using Surveillance.Application.Features.Cases.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using Surveillance.Application.DTOs;
using System.Collections.Generic;
using System;

namespace Surveillance.Application.Tests
{
    public class GetCaseForEditHandlerTests
    {
        [Fact]
        public async void Handle_MapsCaseEditDetails_To_EditCaseDto()
        {
            var mockRepo = new Mock<IRepository>();
            var details = new CaseEditDetails
            {
                Id = 7,
                PatientName = "P",
                Phone = "9123456789",
                DiseaseName = "D",
                AddressOfPatient = "A",
                OnsetDate = DateTime.UtcNow.Date,
                DateReported = DateTime.UtcNow.Date,
                Notes = "N",
                Status = Surveillance.Domain.Enums.CaseStatus.Suspected,
                FacilityId = 3,
                SelectedSymptomIds = new List<int>{1},
                SelectedSampleTypeIds = new List<int>{2},
                SelectedLabTestIds = new List<int>{3}
            };

            mockRepo.Setup(r => r.GetCaseForEditAsync(7)).ReturnsAsync(details);

            var handler = new GetCaseForEditHandler(mockRepo.Object);
            var query = new GetCaseForEditQuery { Id = 7 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(7, result.Id);
            Assert.Equal("P", result.PatientName);
            Assert.Equal(3, result.FacilityId);
            Assert.Single(result.SelectedSymptomIds);
        }
    }
}