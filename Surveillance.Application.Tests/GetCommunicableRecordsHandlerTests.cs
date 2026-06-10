using Moq;
using Xunit;
using Surveillance.Application.Features.Cases.Queries;
using Surveillance.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using Surveillance.Domain.Entities;
using System.Threading;

namespace Surveillance.Application.Tests
{
    public class GetCommunicableRecordsHandlerTests
    {
        [Fact]
        public async void Handle_ReturnsMappedCommunicableRecords()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetCommunicableRecordsAsync(1, 10))
                .ReturnsAsync(new List<CommunicableRecordListItem> { new CommunicableRecordListItem { Id = 5, PatientName = "P", FacilityName = "F", OnsetDate = DateTime.UtcNow } });

            var handler = new GetCommunicableRecordsQueryHandler(mockRepo.Object);

            var query = new GetCommunicableRecordsQuery { PageNumber = 1, PageSize = 10 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(5, result[0].Id);
            Assert.Equal("P", result[0].PatientName);
        }
    }
}