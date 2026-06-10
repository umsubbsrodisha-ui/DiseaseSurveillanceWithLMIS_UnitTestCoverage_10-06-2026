using Moq;
using Xunit;
using Surveillance.Application.Features.GIS.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.DTOs;
using System.Threading;
using System.Collections.Generic;
using System;

namespace Surveillance.Application.Tests
{
    public class GetCaseLocationsHandlerTests
    {
        [Fact]
        public async void Handle_DelegatesToRepository()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetCaseLocationsAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), null))
                .ReturnsAsync(new List<CaseLocationDto> { new CaseLocationDto { CaseId = 1, PatientName = "P" } });

            var handler = new GetCaseLocationsHandler(mockRepo.Object);

            var query = new GetCaseLocationsQuery { FromDate = DateTime.UtcNow.AddDays(-7), ToDate = DateTime.UtcNow };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(1, result[0].CaseId);
        }
    }
}