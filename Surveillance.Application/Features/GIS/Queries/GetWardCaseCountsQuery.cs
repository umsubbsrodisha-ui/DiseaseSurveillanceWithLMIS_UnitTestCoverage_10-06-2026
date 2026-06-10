using MediatR;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Features.GIS.Queries
{
    public class GetWardCaseCountsQuery
        : IRequest<List<WardCaseCountDto>>
    {
        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public int? DiseaseId { get; set; }
    }
}