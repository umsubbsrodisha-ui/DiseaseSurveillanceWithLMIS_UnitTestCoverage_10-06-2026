using Moq;
using Xunit;
using Surveillance.Application.Features.MasterData.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace Surveillance.Application.Tests
{
    public class GetAllSymptomsHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsSymptomsFromRepository()
        {
            // Arrange
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetAllSymptomsAsync())
                .ReturnsAsync(new List<Symptom> { new Symptom { Id = 1, Name = "Fever" } });

            var handler = new GetAllSymptomsHandler(mockRepo.Object);
            var query = new GetAllSymptomsQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Fever", result[0].Name);
        }
    }
}