using Moq;
using Xunit;
using Surveillance.Application.Features.Dashboard.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.DTOs;
using System.Threading;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using UPHC.SurveillanceDashboard.Models;

namespace Surveillance.Application.Tests
{
    public class GetDashboardSummaryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsDashboardDto_ComposedFromRepositoryTasks()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetCommunicableCaseCountAsync(It.IsAny<DateTime>())).ReturnsAsync(10);
            mockRepo.Setup(r => r.GetConfirmedOutbreaksAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<OutbreakDto>());
            mockRepo.Setup(r => r.GetSuspectedClustersAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<OutbreakDto>());
            mockRepo.Setup(r => r.GetFacilityStatsAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<FacilityStatDto>());
            mockRepo.Setup(r => r.GetTrendDataAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<TrendPointDto>());
            mockRepo.Setup(r => r.GetDiseaseDistributionAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<DiseaseDistributionDto>());
            mockRepo.Setup(r => r.GetFacilityChartDataAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<FacilityChartDto>());

            var handler = new GetDashboardSummaryHandler(mockRepo.Object);
            var query = new GetDashboardSummaryQuery { Days = 7 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(10, result.TotalPatients);
        }
    }
}