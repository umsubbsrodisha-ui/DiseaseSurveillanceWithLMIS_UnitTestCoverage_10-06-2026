using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Moq;
using Xunit;
using Surveillance.Infrastructure.Services;
using Surveillance.Infrastructure.Data;
using Surveillance.Infrastructure.Hubs;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Collections.Generic;

namespace Surveillance.Application.Tests
{
    internal class TestDbContextFactory : IDbContextFactory<AppDbContext>
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public TestDbContextFactory(string dbName)
        {
            _options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
        }

        // New overload to accept externally-built options so multiple contexts share the same service provider
        public TestDbContextFactory(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public AppDbContext CreateDbContext()
        {
            return new AppDbContext(_options);
        }
    }

    public class NotificationServiceTests
    {
        private static NotificationService CreateService(AppDbContext db, Mock<IClientProxy> clientProxyMock, out Mock<IHubContext<NotificationHub>> hubContextMock)
        {
            var clientsMock = new Mock<IHubClients>();
            clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(clientProxyMock.Object);

            hubContextMock = new Mock<IHubContext<NotificationHub>>();
            hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);

            var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());

            // seed using dbFactory-created context so NotificationService sees same in-memory db by name
            using (var seed = dbFactory.CreateDbContext())
            {
                seed.Database.EnsureCreated();
            }

            // We return a NotificationService that will create contexts with same db name
            // but for easier assertion we'll pass the original db when needed.
            var service = new NotificationService(hubContextMock.Object, dbFactory);
            return service;
        }

        [Fact]
        public async Task SendNotification_CreatesNotification_And_SendsHubMessage()
        {
            var dbName = Guid.NewGuid().ToString();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            using var db = new AppDbContext(options);
            db.Facilities.Add(new Facility { Id = 101, FacilityName = "F1" });
            db.CaseRecords.Add(new CaseRecord { Id = 10, DiseaseName = "D", FacilityId = 101 });
            db.SaveChanges();

            var clientProxyMock = new Mock<IClientProxy>();
            clientProxyMock.Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var clientsMock = new Mock<IHubClients>();
            clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(clientProxyMock.Object);

            var hubContextMock = new Mock<IHubContext<NotificationHub>>();
            hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);

            var dbFactory = new TestDbContextFactory(options);
            var svc = new NotificationService(hubContextMock.Object, dbFactory);

            await svc.SendNotification(10, NotificationType.NewCase);

            // verify notification created
            using var checkDb = dbFactory.CreateDbContext();
                var n = await checkDb.Notifications.FirstOrDefaultAsync(x => x.CaseRecordId == 10 && x.Type == NotificationType.NewCase);
            Assert.NotNull(n);

            clientProxyMock.Verify();
        }

        [Fact]
        public async Task SendFacilityNotification_AddsRecipients_And_SendsToGroups()
        {
            var dbName = Guid.NewGuid().ToString();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            using var db = new AppDbContext(options);
            db.Facilities.Add(new Facility { Id = 102, FacilityName = "F2" });
            db.Roles.Add(new IdentityRole { Id = "role1", Name = "LT" });
            db.Users.Add(new ApplicationUser { Id = "user100", FacilityId = 102 });
            db.UserRoles.Add(new IdentityUserRole<string> { RoleId = "role1", UserId = "user100" });
            db.CaseRecords.Add(new CaseRecord { Id = 20, DiseaseName = "DX", FacilityId = 102 });
            await db.SaveChangesAsync();

            var clientProxyMock = new Mock<IClientProxy>();
            clientProxyMock.Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var clientsMock = new Mock<IHubClients>();
            clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(clientProxyMock.Object);

            var hubContextMock = new Mock<IHubContext<NotificationHub>>();
            hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);

            var dbFactory = new TestDbContextFactory(options);
            var svc = new NotificationService(hubContextMock.Object, dbFactory);

            await svc.SendFacilityNotification(20, 102, NotificationType.NewCase, "LT");

            using var checkDb = dbFactory.CreateDbContext();
            var n = await checkDb.Notifications.FirstOrDefaultAsync(x => x.CaseRecordId == 20 && x.Type == NotificationType.NewCase);
            Assert.NotNull(n);

            var recipients = await checkDb.NotificationRecipients.Where(r => r.NotificationId == n.Id).ToListAsync();
            Assert.NotEmpty(recipients);

            clientProxyMock.Verify();
        }

        [Fact]
        public async Task SendSurveillanceLabResultNotification_SetsLabResultId_And_Sends()
        {
            var dbName = Guid.NewGuid().ToString();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            using var db = new AppDbContext(options);
            db.Facilities.Add(new Facility { Id = 103, FacilityName = "F3" });
            db.CaseRecords.Add(new CaseRecord { Id = 30, DiseaseName = "DL", FacilityId = 103 });
            await db.SaveChangesAsync();

            var clientProxyMock = new Mock<IClientProxy>();
            clientProxyMock.Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var clientsMock = new Mock<IHubClients>();
            clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(clientProxyMock.Object);

            var hubContextMock = new Mock<IHubContext<NotificationHub>>();
            hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);

            var dbFactory = new TestDbContextFactory(options);
            var svc = new NotificationService(hubContextMock.Object, dbFactory);

            var labResultId = Guid.NewGuid();
            await svc.SendSurveillanceLabResultNotification(30, NotificationType.ConfirmedPositive, labResultId);

            using var checkDb = dbFactory.CreateDbContext();
            var n = await checkDb.Notifications.FirstOrDefaultAsync(x => x.CaseRecordId == 30 && x.LabResultId == labResultId);
            Assert.NotNull(n);

            clientProxyMock.Verify();
        }

        [Fact]
        public async Task MarkAsChecked_MarksNotification()
        {
            var dbName = Guid.NewGuid().ToString();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            using var db = new AppDbContext(options);
            var notif = new Notification { Id = 999, CaseRecordId = 1, FacilityId = 1, DiseaseName = "X" };
            db.Notifications.Add(notif);
            await db.SaveChangesAsync();

            var clientProxyMock = new Mock<IClientProxy>();
            var clientsMock = new Mock<IHubClients>();
            clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(clientProxyMock.Object);
            var hubContextMock = new Mock<IHubContext<NotificationHub>>();
            hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);

            var dbFactory = new TestDbContextFactory(options);
            var svc = new NotificationService(hubContextMock.Object, dbFactory);

            await svc.MarkAsChecked(999);

            using var checkDb = dbFactory.CreateDbContext();
            var n = await checkDb.Notifications.FindAsync(999);
            Assert.True(n.IsChecked);
        }

        [Fact]
        public async Task NotifyDashboardUpdate_SendsDashboardMessage()
        {
            var clientProxyMock = new Mock<IClientProxy>();
            clientProxyMock.Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var clientsMock = new Mock<IHubClients>();
            clientsMock.Setup(c => c.Group(NotificationGroups.Dashboard)).Returns(clientProxyMock.Object);

            var hubContextMock = new Mock<IHubContext<NotificationHub>>();
            hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);

            var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
            var svc = new NotificationService(hubContextMock.Object, dbFactory);

            await svc.NotifyDashboardUpdate();

            clientProxyMock.Verify();
        }
    }
}
