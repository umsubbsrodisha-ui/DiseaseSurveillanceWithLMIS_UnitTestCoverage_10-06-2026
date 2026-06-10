using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;

namespace Surveillance.Application.Features.Notifications.Queries
{
    public class GetNotificationsHandler
        : IRequestHandler<GetNotificationsQuery, List<NotificationDto>>
    {
        private readonly IRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetNotificationsHandler(
            IRepository repository,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<NotificationDto>> Handle(GetNotificationsQuery request,CancellationToken cancellationToken)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                return new List<NotificationDto>();

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return new List<NotificationDto>();

            return await _repository.GetNotificationsForUserAsync(userId);
        }
    }
}






































//using MediatR;
//using Microsoft.AspNetCore.Http;
//using System.Security.Claims;
//using Surveillance.Application.DTOs;
//using Surveillance.Application.Interfaces.Repositories;

//namespace Surveillance.Application.Features.Notifications.Queries
//{
//    public class GetNotificationsHandler
//        : IRequestHandler<GetNotificationsQuery, List<NotificationDto>>
//    {
//        private readonly IRepository _repository;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public GetNotificationsHandler(
//            IRepository repository,
//            IHttpContextAccessor httpContextAccessor)
//        {
//            _repository = repository;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        public async Task<List<NotificationDto>> Handle(
//            GetNotificationsQuery request,
//            CancellationToken cancellationToken)
//        {
//            var user = _httpContextAccessor.HttpContext?.User;

//            if (user?.Identity?.IsAuthenticated != true)
//                return new List<NotificationDto>();

//            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//            if (string.IsNullOrWhiteSpace(userId))
//                return new List<NotificationDto>();

//            var isLT = user.IsInRole("LT");
//            var isMB = user.IsInRole("MB");
//            var isMO = user.IsInRole("MO");

//            var isFacilityUser = isLT || isMB || isMO;

//            if (isFacilityUser)
//            {
//                var notifications = await _repository.GetAllNotificationsAsync();

//                return notifications.Select(n => new NotificationDto
//                {
//                    Id = n.Id,
//                    DiseaseName = n.DiseaseName,
//                    IsChecked = n.IsChecked,
//                    Timestamp = n.Timestamp,
//                    Type = n.Type.ToString(),
//                    CaseRecordId = n.CaseRecordId,
//                    FacilityId = n.FacilityId,
//                    FacilityName = n.FacilityName,
//                    LabResultId = n.LabResultId
//                }).ToList();
//            }

//            return await _repository.GetGlobalNotificationsForUserAsync(userId);
//        }
//    }
//}























//using MediatR;
//using Surveillance.Application.DTOs;
//using Surveillance.Application.Interfaces.Repositories;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Surveillance.Application.Features.Notifications.Queries
//{
//    public class GetNotificationsHandler : IRequestHandler<GetNotificationsQuery, List<NotificationDto>>
//    {
//        private readonly IRepository _repository;

//        public GetNotificationsHandler(IRepository repository)
//        {
//            _repository = repository;
//        }

//        public async Task<List<NotificationDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
//        {
//            var notifications = await _repository.GetAllNotificationsAsync();

//            return notifications.Select(n => new NotificationDto
//            {
//                Id = n.Id,
//                DiseaseName = n.DiseaseName,
//                IsChecked = n.IsChecked,
//                Timestamp = n.Timestamp,
//                Type = n.Type.ToString(),
//                CaseRecordId = n.CaseRecordId,
//                FacilityId = n.FacilityId,
//                FacilityName = n.FacilityName,
//                LabResultId = n.LabResultId,
//            }).ToList();
//        }
//    }
//}