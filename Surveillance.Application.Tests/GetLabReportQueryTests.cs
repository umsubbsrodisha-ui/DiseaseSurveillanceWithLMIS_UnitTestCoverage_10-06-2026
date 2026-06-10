using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System;

namespace Surveillance.Application.Tests
{
    public class GetLabReportQueryTests
    {
        [Fact]
        public async void Handle_ReturnsNull_WhenNoReport()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetLabReportByIdAsync(It.IsAny<Guid>())).ReturnsAsync((LabReportDetails?)null);

            var handler = new GetLabReportByIdHandler(mockRepo.Object);
            var query = new GetLabReportByIdQuery { LabResultId = Guid.NewGuid() };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Null(result);
        }
    }
}