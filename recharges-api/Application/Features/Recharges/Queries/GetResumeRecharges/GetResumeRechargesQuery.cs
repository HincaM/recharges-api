
using Microsoft.EntityFrameworkCore;
using recharges_api.Domain.Entities;
using recharges_api.Infrastructure.Context;
using System.Collections.Immutable;

namespace recharges_api.Application.Features.Recharges.Queries.GetResumeRecharges
{
    public record GetResumeRechargesQuery: IRequest<ErrorOr<List<ResumeRechargeDto>>>;

    public sealed class GetResumeRechargesQueryHandler(ApplicationContext _context) : IRequestHandler<GetResumeRechargesQuery, ErrorOr<List<ResumeRechargeDto>>>
    {
        public async Task<ErrorOr<List<ResumeRechargeDto>>> Handle(GetResumeRechargesQuery request, CancellationToken cancellationToken)
        {
            IQueryable<Operator> queryOperators = _context.Set<Operator>();

            return await queryOperators
                .GroupBy(ng => new { ng.Id, ng.Name })
                .Select(s => new ResumeRechargeDto(
                              s.Key.Id,
                              s.Key.Name,
                              s.Sum(s => s.Recharges.Any() ? s.Recharges.Sum(s => s.Amount) : 0),
                              s.Sum(s => s.Recharges.Any() ? s.Recharges.Count() : 0)
                        )
                )
                .ToListAsync(cancellationToken);
        
            /*IQueryable<Recharge> queryRecharges = _context.Set<Recharge>();
            var x = await (from ope in queryOperators
                          join recharge in queryRecharges
                            on ope.Id equals recharge.OperatorId into lf
                          from recharge in lf.DefaultIfEmpty()
                          group ope by new { recharge.OperatorId, recharge.Operator.Name } into gb
                          select new ResumeRechargeDto(
                              gb.Key.OperatorId, 
                              gb.Key.Name, 
                              gb.Any() ? gb.Sum(ss => ss != null ? ss.Amount : 0): 0, 
                              gb.Any() ? gb.Count(): 0))
                .ToListAsync(cancellationToken);

            return x;*/
            
        }
    }
}
