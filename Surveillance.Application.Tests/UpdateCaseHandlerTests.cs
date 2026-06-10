using Moq;
using Xunit;
using Surveillance.Application.Features.Cases.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace Surveillance.Application.Tests
{
    public class UpdateCaseHandlerTests
    {
        [Fact]
        public async Task Handle_CallsRepositoryAndReturnsResult()
        {
            var mockRepo = new Mock<IRepository>();

            mockRepo.Setup(r => r.UpdateCaseDetailsAsync(
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<System.DateTime>(), It.IsAny<System.DateTime>(), It.IsAny<string?>(), It.IsAny<System.Collections.Generic.List<int>>(), It.IsAny<System.Collections.Generic.List<int>>(), It.IsAny<System.Collections.Generic.List<int>>()))
                .ReturnsAsync(true);

            var handler = new UpdateCaseHandler(mockRepo.Object);

            var cmd = new UpdateCaseCommand
            {
                Id = 5,
                PatientName = "P",
                Phone = "9123456789",
                DiseaseName = "D",
                AddressOfPatient = "A",
                OnsetDate = DateTime.UtcNow.Date,
                DateReported = DateTime.UtcNow.Date,
                Notes = "N",
                SymptomIds = new System.Collections.Generic.List<int>{1},
                SampleTypeIds = new System.Collections.Generic.List<int>{2},
                LabTestIds = new System.Collections.Generic.List<int>{3}
            };

            var result = await handler.Handle(cmd, CancellationToken.None);

            Assert.True(result);
            mockRepo.Verify(r => r.UpdateCaseDetailsAsync(
                5, "P", "9123456789", "D", "A", It.IsAny<System.DateTime>(), It.IsAny<System.DateTime>(), 
                "N", It.IsAny<System.Collections.Generic.List<int>>(), It.IsAny<System.Collections.Generic.List<int>>(), 
                It.IsAny<System.Collections.Generic.List<int>>() ), Times.Once);
        }
    }
}