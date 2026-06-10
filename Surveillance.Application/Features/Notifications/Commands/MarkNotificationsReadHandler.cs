using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Surveillance.Application.Interfaces.Repositories;

namespace Surveillance.Application.Features.Notifications.Commands
{
    public class MarkNotificationsReadHandler
        : IRequestHandler<MarkNotificationsReadCommand>
    {
        private readonly IRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MarkNotificationsReadHandler(
            IRepository repository,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task Handle(
            MarkNotificationsReadCommand request,
            CancellationToken cancellationToken)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                return;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return;

            await _repository.MarkNotificationsReadForUserAsync(
                userId,
                request.NotificationIds);
        }
    }
}






































//using MediatR;
//using Microsoft.AspNetCore.Http;
//using System.Security.Claims;
//using Surveillance.Application.Interfaces.Repositories;

//namespace Surveillance.Application.Features.Notifications.Commands
//{
//    public class MarkNotificationsReadHandler
//        : IRequestHandler<MarkNotificationsReadCommand>
//    {
//        private readonly IRepository _repository;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public MarkNotificationsReadHandler(
//            IRepository repository,
//            IHttpContextAccessor httpContextAccessor)
//        {
//            _repository = repository;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        public async Task Handle(
//            MarkNotificationsReadCommand request,
//            CancellationToken cancellationToken)
//        {
//            var user = _httpContextAccessor.HttpContext?.User;

//            if (user?.Identity?.IsAuthenticated != true)
//                return;

//            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//            if (string.IsNullOrWhiteSpace(userId))
//                return;

//            var isLT = user.IsInRole("LT");
//            var isMB = user.IsInRole("MB");
//            var isMO = user.IsInRole("MO");

//            var isFacilityUser = isLT || isMB || isMO;

//            if (isFacilityUser)
//            {
//                foreach (var id in request.NotificationIds)
//                {
//                    var notification = await _repository.GetNotificationByIdAsync(id);

//                    if (notification != null)
//                    {
//                        notification.IsChecked = true;
//                        await _repository.UpdateNotificationAsync(notification);
//                    }
//                }

//                return;
//            }

//            await _repository.MarkNotificationsReadForUserAsync(
//                userId,
//                request.NotificationIds);
//        }
//    }
//}
































//using MediatR;
//using Surveillance.Application.Interfaces.Repositories;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Surveillance.Application.Features.Notifications.Commands
//{
//    public class MarkNotificationsReadHandler : IRequestHandler<MarkNotificationsReadCommand>
//    {
//        private readonly IRepository _repository;

//        public MarkNotificationsReadHandler(IRepository repository)
//        {
//            _repository = repository;
//        }

//        public async Task Handle(MarkNotificationsReadCommand request, CancellationToken cancellationToken)
//        {
//            foreach (var id in request.NotificationIds)
//            {
//                var notification = await _repository.GetNotificationByIdAsync(id);
//                if (notification != null)
//                {
//                    notification.IsChecked = true;
//                    await _repository.UpdateNotificationAsync(notification);
//                }
//            }
//        }
//    }
//}
