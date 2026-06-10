using Moq;
using Xunit;
using Surveillance.Application.Features.Facilities.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using Surveillance.Application.DTOs;
using System.Threading.Tasks;
using System;

namespace Surveillance.Application.Tests
{
    public class GetCasesByFacilityHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsFacilityCasesDto()
        {
            var mockRepo = new Mock<IRepository>();

            mockRepo.Setup(r => r.GetFacilityByIdAsync(2))
                .ReturnsAsync(new FacilityInfo { FacilityName = "F2", FacilityAddress = "A2" });

            mockRepo.Setup(r => r.GetCasesByFacilityAsync(2, 1, 10))
                .ReturnsAsync(new List<FacilityCaseInfo> { new FacilityCaseInfo { Id = 11, CreatedDate = DateTime.UtcNow, DiseaseName = "D1", PatientName = "P1" } });

            mockRepo.Setup(r => r.GetCasesCountByFacilityAsync(2)).ReturnsAsync(1);

            var handler = new GetCasesByFacilityHandler(mockRepo.Object);

            var query = new GetCasesByFacilityQuery { FacilityId = 2, Page = 1, PageSize = 10 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal("F2", result.FacilityName);
            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Cases);
            Assert.Equal(11, result.Cases.First().Id);
        }
    }
}