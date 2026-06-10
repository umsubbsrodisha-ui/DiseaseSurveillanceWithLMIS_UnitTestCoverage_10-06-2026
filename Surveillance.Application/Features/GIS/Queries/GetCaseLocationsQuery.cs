using MediatR;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Features.GIS.Queries
{
    public class GetCaseLocationsQuery : IRequest<List<CaseLocationDto>>
    {
        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public int? DiseaseId { get; set; }
    }
}