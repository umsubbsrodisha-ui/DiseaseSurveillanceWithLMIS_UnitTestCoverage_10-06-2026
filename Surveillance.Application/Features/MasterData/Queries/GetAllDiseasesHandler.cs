using MediatR;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;

namespace Surveillance.Application.Features.MasterData.Queries
{
    public class GetAllDiseasesHandler
        : IRequestHandler<GetAllDiseasesQuery, List<Disease>>
    {
        private readonly IRepository _repository;

        public GetAllDiseasesHandler(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Disease>> Handle(
            GetAllDiseasesQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetAllDiseasesAsync();
        }
    }
}