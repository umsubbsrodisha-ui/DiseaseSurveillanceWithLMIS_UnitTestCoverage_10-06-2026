using Moq;
using Xunit;
using Surveillance.Application.Features.Dashboard.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Surveillance.Application.Tests
{
    public class GetFacilityDiseaseBreakdownHandlerTests
    {
        [Fact]
        public async void Handle_GroupsAndMapsFacilityDiseaseData()
        {
            var mockRepo = new Mock<IRepository>();
            mockRepo.Setup(r => r.GetAllFacilitiesAsync()).ReturnsAsync(new List<FacilityDiseaseData>
            {
                new FacilityDiseaseData { FacilityId = 1, FacilityName = "F1", DiseaseName = "D1", Count = 5 },
                new FacilityDiseaseData { FacilityId = 1, FacilityName = "F1", DiseaseName = "D2", Count = 2 },
                new FacilityDiseaseData { FacilityId = 2, FacilityName = "F2", DiseaseName = "D3", Count = 3 }
            });

            var handler = new GetFacilityDiseaseBreakdownHandler(mockRepo.Object);

            var query = new GetFacilityDiseaseBreakdownQuery { Days = 7 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(2, result.Count);
            var f1 = result.First(r => r.FacilityId == 1);
            Assert.True(f1.Diseases.Count >= 1);
        }
    }
}