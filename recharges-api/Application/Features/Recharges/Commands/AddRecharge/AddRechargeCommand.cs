using recharges_api.Domain.Entities;
using recharges_api.Infrastructure.Context;

namespace recharges_api.Application.Features.Recharges.Commands.AddRecharge
{
    public record AddRechargeCommand(int OperatorId, string PhoneNumber, decimal Amount): IRequest<ErrorOr<bool>>;

    public sealed class AddRechargeCommandHandler(ApplicationContext _context) : IRequestHandler<AddRechargeCommand, ErrorOr<bool>>
    {
        public async Task<ErrorOr<bool>> Handle(AddRechargeCommand request, CancellationToken cancellationToken)
        {
            await _context.Set<Recharge>()
                .AddAsync(new Recharge { Amount = request.Amount, OperatorId = request.OperatorId, CreateAt = DateTime.Now }, cancellationToken);

            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
