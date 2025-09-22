using Microsoft.EntityFrameworkCore;
using recharges_api.Domain.Entities;
using recharges_api.Infrastructure.Context;

namespace recharges_api.Application.Features.Operators.Queries.GetOperators
{
    public record GetOperatorsQuery: IRequest<ErrorOr<List<OperatorDto>>>;

    public sealed class GetOperatorsQueryHandler(ApplicationContext _context) : IRequestHandler<GetOperatorsQuery, ErrorOr<List<OperatorDto>>>
    {
        public async Task<ErrorOr<List<OperatorDto>>> Handle(GetOperatorsQuery request, CancellationToken cancellationToken)
            => await _context.Set<Operator>()
              .Select(s => new OperatorDto(s.Id, s.Name))
              .ToListAsync(cancellationToken);
    }
}
