using Moq;
using Xunit;
using Surveillance.Application.Features.MasterData.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace Surveillance.Application.Tests
{
    public class GetAllDiseasesHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsDiseasesFromRepository()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetAllDiseasesAsync())
                .ReturnsAsync(new List<Disease> { new Disease { Id = 1, Name = "D1" } });

            var handler = new GetAllDiseasesHandler(mockRepo.Object);
            var query = new GetAllDiseasesQuery();

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("D1", result[0].Name);
        }
    }
}