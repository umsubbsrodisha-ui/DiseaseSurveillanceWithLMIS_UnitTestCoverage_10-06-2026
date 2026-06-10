using Moq;
using Xunit;
using Surveillance.Application.Features.Samples.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System.Collections.Generic;
using System;

namespace Surveillance.Application.Tests
{
    public class GetSampleQueueHandlerTests
    {
        [Fact]
        public async void Handle_MapsSampleQueueItems()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetSampleQueueByFacilityAsync(2))
                .ReturnsAsync(new List<SampleQueueDetails> { new SampleQueueDetails { SampleId = Guid.NewGuid(), CaseRecordId = 1, PatientName = "P" } });

            var handler = new GetSampleQueueHandler(mockRepo.Object);
            var query = new GetSampleQueueQuery { FacilityId = 2 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(1, result[0].CaseRecordId);
        }
    }
}