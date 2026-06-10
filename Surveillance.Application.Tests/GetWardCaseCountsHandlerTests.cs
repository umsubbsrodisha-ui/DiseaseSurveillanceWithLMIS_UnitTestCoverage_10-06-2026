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
    public class GetWardCaseCountsHandlerTests
    {
        [Fact]
        public async void Handle_DelegatesToRepository()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetWardCaseCountsAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), null))
                .ReturnsAsync(new List<WardCaseCountDto> { new WardCaseCountDto { WardNo = "1", CaseCount = 5 } });

            var handler = new GetWardCaseCountsHandler(mockRepo.Object);

            var query = new GetWardCaseCountsQuery { FromDate = DateTime.UtcNow.AddDays(-7), ToDate = DateTime.UtcNow };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal("1", result[0].WardNo);
        }
    }
}