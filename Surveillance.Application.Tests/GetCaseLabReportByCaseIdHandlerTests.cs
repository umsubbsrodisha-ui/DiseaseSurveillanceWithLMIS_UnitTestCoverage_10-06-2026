using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.DTOs;
using System.Threading;
using System;

namespace Surveillance.Application.Tests
{
    public class GetCaseLabReportByCaseIdHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsCaseLabReportDto_WhenExists()
        {
            var mockRepo = new Mock<IRepository>();
            var dto = new CaseLabReportDto
            {
                CaseRecordId = 1,
                PatientName = "P",
                Phone = "9123456789",
                DiseaseName = "D",
                FacilityName = "F",
                SampleType = "S",
                Barcode = "B",
                CollectedAt = DateTime.UtcNow,
                IsVerified = true
            };

            mockRepo.Setup(r => r.GetCaseLabReportByCaseIdAsync(1)).ReturnsAsync(dto);

            var handler = new GetCaseLabReportByCaseIdHandler(mockRepo.Object);
            var query = new GetCaseLabReportByCaseIdQuery { CaseRecordId = 1 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(1, result.CaseRecordId);
            Assert.Equal("P", result.PatientName);
        }
    }
}