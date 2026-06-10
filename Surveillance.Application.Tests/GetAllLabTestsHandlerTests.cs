using Moq;
using Xunit;
using Surveillance.Application.Features.Cases.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace Surveillance.Application.Tests
{
    public class GetAllLabTestsHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsLabTestsFromRepository()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetAllLabTestsAsync())
                .ReturnsAsync(new List<LabTest> { new LabTest { Name = "T1" } });

            var handler = new GetAllLabTestsHandler(mockRepo.Object);
            var query = new GetAllLabTestsQuery();

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("T1", result[0].Name);
        }
    }
}