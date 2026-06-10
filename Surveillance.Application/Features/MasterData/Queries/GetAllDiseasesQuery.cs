using MediatR;
using Surveillance.Domain.Entities;

namespace Surveillance.Application.Features.MasterData.Queries
{
    public class GetAllDiseasesQuery : IRequest<List<Disease>>
    {
    }
}