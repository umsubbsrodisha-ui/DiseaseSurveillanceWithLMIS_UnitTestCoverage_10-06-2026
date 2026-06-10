using Moq;
using Xunit;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System.Collections.Generic;
using System;

namespace Surveillance.Application.Tests
{
    public class GetLabWorkbenchHandlerTests
    {
        [Fact]
        public async void Handle_MapsRepositoryItemsToDto()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetLabWorkbenchByFacilityAsync(2))
                .ReturnsAsync(new List<LabWorkbenchDetails> { new LabWorkbenchDetails { CaseRecordLabTestId = Guid.NewGuid(), CaseRecordId = 1, PatientName = "P" } });

            var handler = new GetLabWorkbenchHandler(mockRepo.Object);

            var query = new GetLabWorkbenchQuery { FacilityId = 2 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(1, result[0].CaseRecordId);
        }
    }
}