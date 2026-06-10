using Moq;
using Xunit;
using Surveillance.Application.Features.MasterData.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace Surveillance.Application.Tests
{
    public class GetAllSampleTypesHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsSampleTypesFromRepository()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetAllSampleTypesAsync())
                .ReturnsAsync(new List<SampleType> { new SampleType { Id = 1, Name = "S1" } });

            var handler = new GetAllSampleTypesHandler(mockRepo.Object);
            var query = new GetAllSampleTypesQuery();

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal("S1", result[0].Name);
        }
    }
}