using MediatR;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;

namespace Surveillance.Application.Features.GIS.Queries
{
    public class GetCaseLocationsHandler
        : IRequestHandler<GetCaseLocationsQuery, List<CaseLocationDto>>
    {
        private readonly IRepository _repository;

        public GetCaseLocationsHandler(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CaseLocationDto>> Handle(
            GetCaseLocationsQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetCaseLocationsAsync(
                request.FromDate,
                request.ToDate,
                request.DiseaseId);
        }
    }
}