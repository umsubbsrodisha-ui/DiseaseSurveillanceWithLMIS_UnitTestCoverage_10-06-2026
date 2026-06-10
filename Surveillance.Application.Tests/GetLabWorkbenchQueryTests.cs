using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System;

namespace Surveillance.Application.Tests
{
    public class GetLabWorkbenchQueryTests
    {
        [Fact]
        public async void Handle_ReturnsWorkbenchItems()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetLabWorkbenchByFacilityAsync(1))
                .ReturnsAsync(new List<LabWorkbenchDetails> { new LabWorkbenchDetails { CaseRecordId = 1 } });

            var handler = new GetLabWorkbenchHandler(mockRepo.Object);
            var query = new GetLabWorkbenchQuery { FacilityId = 1 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(1, result[0].CaseRecordId);
        }
    }
}