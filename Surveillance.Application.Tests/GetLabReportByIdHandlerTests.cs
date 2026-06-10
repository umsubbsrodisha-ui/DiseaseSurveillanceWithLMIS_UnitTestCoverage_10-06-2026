using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System;
using System.Threading;

namespace Surveillance.Application.Tests
{
    public class GetLabReportByIdHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsLabReportDto_WhenReportExists()
        {
            var mockRepo = new Mock<IRepository>();
            var report = new LabReportDetails
            {
                LabResultId = Guid.NewGuid(),
                CaseRecordLabTestId = Guid.NewGuid(),
                CaseRecordId = 1,
                PatientName = "P",
                Phone = "9123456789",
                DiseaseName = "D",
                FacilityName = "F",
                SampleTypeName = "ST",
                SampleBarcode = "B",
                LabTestName = "LT",
                ResultValue = "RV",
                ResultStatus = Surveillance.Domain.Enums.LabResultStatus.Positive,
                EnteredAt = DateTime.UtcNow,
                IsVerified = true,
                Remarks = "R",
                ReportLink = "path"
            };

            mockRepo.Setup(r => r.GetLabReportByIdAsync(report.LabResultId)).ReturnsAsync(report);

            var handler = new GetLabReportByIdHandler(mockRepo.Object);
            var query = new GetLabReportByIdQuery { LabResultId = report.LabResultId };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(report.LabResultId, result.LabResultId);
            Assert.Equal("P", result.PatientName);
        }
    }
}