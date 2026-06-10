using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using Surveillance.Application.DTOs;
using Surveillance.Application.Features.Cases.Commands;
using Surveillance.Application.Features.Cases.Queries;
using Surveillance.Application.Features.Lab.Commands;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Features.Notifications.Commands;
using Surveillance.Application.Features.Notifications.Queries;
using Surveillance.Application.Features.Samples.Commands;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Xunit;

namespace Surveillance.Application.Tests;

public class HandlerBranchCompletionTests
{
    [Fact]
    public async Task UpdateCaseStatus_ReturnsFalse_WhenStatusAlreadySame()
    {
        var repository = new Mock<IRepository>();
        var notificationService = new Mock<INotificationService>();
        var mediator = new Mock<IMediator>();

        repository
            .Setup(r => r.GetCaseById_ForUpdateAsync(5))
            .ReturnsAsync(new CaseRecord { Id = 5, Status = CaseStatus.Confirmed });

        var handler = new UpdateCaseStatusHandler(repository.Object, notificationService.Object, mediator.Object);

        var result = await handler.Handle(
            new UpdateCaseStatusCommand { Id = 5, NewStatus = CaseStatus.Confirmed },
            CancellationToken.None);

        Assert.False(result);
        repository.Verify(r => r.UpdateCaseAsync(It.IsAny<CaseRecord>()), Times.Never);
        notificationService.Verify(n => n.SendNotification(It.IsAny<int>(), It.IsAny<NotificationType>()), Times.Never);
        mediator.Verify(m => m.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCaseStatus_SendsNegativeNotification_AndSetsLabConfirmedDate()
    {
        var repository = new Mock<IRepository>();
        var notificationService = new Mock<INotificationService>();
        var mediator = new Mock<IMediator>();
        var caseRecord = new CaseRecord { Id = 7, Status = CaseStatus.Suspected };

        repository.Setup(r => r.GetCaseById_ForUpdateAsync(7)).ReturnsAsync(caseRecord);
        repository.Setup(r => r.UpdateCaseAsync(caseRecord)).Returns(Task.CompletedTask);

        var handler = new UpdateCaseStatusHandler(repository.Object, notificationService.Object, mediator.Object);

        var result = await handler.Handle(
            new UpdateCaseStatusCommand { Id = 7, NewStatus = CaseStatus.Negative },
            CancellationToken.None);

        Assert.True(result);
        Assert.Equal(CaseStatus.Negative, caseRecord.Status);
        Assert.NotNull(caseRecord.LabConfirmedDate);
        notificationService.Verify(n => n.SendNotification(7, NotificationType.ConfirmedNegative), Times.Once);
        mediator.Verify(m => m.Publish(It.IsAny<Surveillance.Application.Features.Dashboard.Notifications.DashboardDataRefreshed>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateSampleStatus_ReturnsTrue_WithoutNotification_ForStatusWithoutExplicitNotification()
    {
        var repository = new Mock<IRepository>();
        var notificationService = new Mock<INotificationService>();
        var sampleId = Guid.NewGuid();

        repository
            .Setup(r => r.UpdateSampleStatusAsync(sampleId, SampleStatus.Tested, null, null, null, null))
            .ReturnsAsync(true);

        repository
            .Setup(r => r.GetSampleNotificationDetailsAsync(sampleId))
            .ReturnsAsync(new SampleNotificationDetails
            {
                SampleId = sampleId,
                CaseRecordId = 10,
                FacilityId = 20
            });

        var handler = new UpdateSampleStatusHandler(repository.Object, notificationService.Object);

        var result = await handler.Handle(
            new UpdateSampleStatusCommand { SampleId = sampleId, NewStatus = SampleStatus.Tested },
            CancellationToken.None);

        Assert.True(result);
        notificationService.Verify(
            n => n.SendFacilityNotification(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<NotificationType>(), It.IsAny<string[]>()),
            Times.Never);
    }

    [Fact]
    public async Task EnterLabResult_WhenNotVerified_ReturnsTrue_WithoutCheckingAllTests()
    {
        var repository = new Mock<IRepository>();
        var notificationService = new Mock<INotificationService>();
        var labTestId = Guid.NewGuid();
        var labResultId = Guid.NewGuid();

        repository
            .Setup(r => r.EnterLabResultAsync(labTestId, "Reactive", LabResultStatus.Positive, "lt-user", false, null, "draft", null))
            .ReturnsAsync(labResultId);

        repository
            .Setup(r => r.GetLabResultNotificationDetailsAsync(labTestId))
            .ReturnsAsync(new LabResultNotificationDetails
            {
                CaseRecordLabTestId = labTestId,
                CaseRecordId = 15,
                FacilityId = 25
            });

        var handler = new EnterLabResultHandler(repository.Object, notificationService.Object);

        var result = await handler.Handle(
            new EnterLabResultCommand
            {
                CaseRecordLabTestId = labTestId,
                ResultValue = "Reactive",
                ResultStatus = LabResultStatus.Positive,
                EnteredByUserId = "lt-user",
                IsVerified = false,
                Remarks = "draft"
            },
            CancellationToken.None);

        Assert.True(result);
        repository.Verify(r => r.AreAllLabTestsVerifiedForCaseAsync(It.IsAny<int>()), Times.Never);
        repository.Verify(r => r.HasAnyPositiveLabResultForCaseAsync(It.IsAny<int>()), Times.Never);
        notificationService.Verify(
            n => n.SendFacilityLabResultNotification(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<NotificationType>(), It.IsAny<Guid>(), It.IsAny<string[]>()),
            Times.Never);
    }

    [Fact]
    public async Task EnterLabResult_WhenAllTestsVerifiedAndNoPositiveResult_SendsNegativeSurveillanceNotification()
    {
        var repository = new Mock<IRepository>();
        var notificationService = new Mock<INotificationService>();
        var labTestId = Guid.NewGuid();
        var labResultId = Guid.NewGuid();

        repository
            .Setup(r => r.EnterLabResultAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<LabResultStatus>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .ReturnsAsync(labResultId);

        repository
            .Setup(r => r.GetLabResultNotificationDetailsAsync(labTestId))
            .ReturnsAsync(new LabResultNotificationDetails
            {
                CaseRecordLabTestId = labTestId,
                CaseRecordId = 31,
                FacilityId = 41
            });

        repository.Setup(r => r.AreAllLabTestsVerifiedForCaseAsync(31)).ReturnsAsync(true);
        repository.Setup(r => r.HasAnyPositiveLabResultForCaseAsync(31)).ReturnsAsync(false);

        var handler = new EnterLabResultHandler(repository.Object, notificationService.Object);

        var result = await handler.Handle(
            new EnterLabResultCommand
            {
                CaseRecordLabTestId = labTestId,
                ResultValue = "Negative",
                ResultStatus = LabResultStatus.Negative,
                IsVerified = true,
                VerifiedByUserId = "mb-user"
            },
            CancellationToken.None);

        Assert.True(result);
        notificationService.Verify(
            n => n.SendFacilityLabResultNotification(31, 41, NotificationType.LabResultApproved, labResultId, It.Is<string[]>(roles => roles.SequenceEqual(new[] { "MO" }))),
            Times.Once);
        notificationService.Verify(
            n => n.SendSurveillanceLabResultNotification(31, NotificationType.ConfirmedNegative, labResultId),
            Times.Once);
    }

    [Fact]
    public async Task GetNotifications_ReturnsEmpty_WhenHttpContextMissing()
    {
        var repository = new Mock<IRepository>();
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns((HttpContext?)null);

        var handler = new GetNotificationsHandler(repository.Object, httpContextAccessor.Object);

        var result = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);

        Assert.Empty(result);
        repository.Verify(r => r.GetNotificationsForUserAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetNotifications_ReturnsEmpty_WhenAuthenticatedUserHasNoNameIdentifier()
    {
        var repository = new Mock<IRepository>();
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns(CreateHttpContext(Array.Empty<Claim>()));

        var handler = new GetNotificationsHandler(repository.Object, httpContextAccessor.Object);

        var result = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);

        Assert.Empty(result);
        repository.Verify(r => r.GetNotificationsForUserAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetNotifications_ReturnsUserNotifications_WhenAuthenticatedUserHasNameIdentifier()
    {
        var expected = new List<NotificationDto>
        {
            new() { Id = 1, CaseRecordId = 2, FacilityId = 3, Type = NotificationType.NewCase.ToString() }
        };
        var repository = new Mock<IRepository>();
        var httpContextAccessor = new Mock<IHttpContextAccessor>();

        repository.Setup(r => r.GetNotificationsForUserAsync("user-1")).ReturnsAsync(expected);
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns(CreateHttpContext(new[] { new Claim(ClaimTypes.NameIdentifier, "user-1") }));

        var handler = new GetNotificationsHandler(repository.Object, httpContextAccessor.Object);

        var result = await handler.Handle(new GetNotificationsQuery(), CancellationToken.None);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task MarkNotificationsRead_ReturnsWithoutRepositoryCall_WhenUserIsUnauthenticated()
    {
        var repository = new Mock<IRepository>();
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        var identity = new ClaimsIdentity();
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns(new DefaultHttpContext { User = new ClaimsPrincipal(identity) });

        var handler = new MarkNotificationsReadHandler(repository.Object, httpContextAccessor.Object);

        await handler.Handle(new MarkNotificationsReadCommand { NotificationIds = new List<int> { 1, 2 } }, CancellationToken.None);

        repository.Verify(r => r.MarkNotificationsReadForUserAsync(It.IsAny<string>(), It.IsAny<List<int>>()), Times.Never);
    }

    [Fact]
    public async Task MarkNotificationsRead_ReturnsWithoutRepositoryCall_WhenUserIdMissing()
    {
        var repository = new Mock<IRepository>();
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns(CreateHttpContext(Array.Empty<Claim>()));

        var handler = new MarkNotificationsReadHandler(repository.Object, httpContextAccessor.Object);

        await handler.Handle(new MarkNotificationsReadCommand { NotificationIds = new List<int> { 3, 4 } }, CancellationToken.None);

        repository.Verify(r => r.MarkNotificationsReadForUserAsync(It.IsAny<string>(), It.IsAny<List<int>>()), Times.Never);
    }

    [Fact]
    public async Task MarkNotificationsRead_CallsRepository_WhenAuthenticatedUserHasNameIdentifier()
    {
        var repository = new Mock<IRepository>();
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        var ids = new List<int> { 5, 6 };
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns(CreateHttpContext(new[] { new Claim(ClaimTypes.NameIdentifier, "user-2") }));

        var handler = new MarkNotificationsReadHandler(repository.Object, httpContextAccessor.Object);

        await handler.Handle(new MarkNotificationsReadCommand { NotificationIds = ids }, CancellationToken.None);

        repository.Verify(r => r.MarkNotificationsReadForUserAsync("user-2", ids), Times.Once);
    }

    [Fact]
    public async Task GetLabReportById_ReturnsNull_WhenRepositoryReturnsNull()
    {
        var repository = new Mock<IRepository>();
        var labResultId = Guid.NewGuid();
        repository.Setup(r => r.GetLabReportByIdAsync(labResultId)).ReturnsAsync((LabReportDetails?)null);

        var handler = new GetLabReportByIdHandler(repository.Object);

        var result = await handler.Handle(new GetLabReportByIdQuery { LabResultId = labResultId }, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCaseById_ReturnsNull_WhenRepositoryReturnsNull()
    {
        var repository = new Mock<IRepository>();
        repository.Setup(r => r.GetCaseByIdAsync(999)).ReturnsAsync((CaseRecordDetails?)null);

        var handler = new GetCaseByIdHandler(repository.Object);

        var result = await handler.Handle(new GetCaseByIdQuery { Id = 999 }, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCaseForEdit_ReturnsNull_WhenRepositoryReturnsNull()
    {
        var repository = new Mock<IRepository>();
        repository.Setup(r => r.GetCaseForEditAsync(999)).ReturnsAsync((CaseEditDetails?)null);

        var handler = new GetCaseForEditHandler(repository.Object);

        var result = await handler.Handle(new GetCaseForEditQuery { Id = 999 }, CancellationToken.None);

        Assert.Null(result);
    }

    private static DefaultHttpContext CreateHttpContext(IEnumerable<Claim> claims)
    {
        var identity = new ClaimsIdentity(claims, authenticationType: "UnitTest");
        return new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
    }
}
