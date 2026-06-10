using MediatR;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;

namespace Surveillance.Application.Features.GIS.Queries
{
    public class GetWardCaseCountsHandler
        : IRequestHandler<GetWardCaseCountsQuery, List<WardCaseCountDto>>
    {
        private readonly IRepository _repository;

        public GetWardCaseCountsHandler(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<WardCaseCountDto>> Handle(
            GetWardCaseCountsQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetWardCaseCountsAsync(
                request.FromDate,
                request.ToDate,
                request.DiseaseId);
        }
    }
}