
using recharges_api.Domain.Entities;
using recharges_api.Infrastructure.Context;

namespace recharges_api.Application.Features.Operators.Commands.CreateOperator
{
    public record CreateOperatorCommand(string Name): IRequest<ErrorOr<int>>;

    public sealed class CreateOperatorCommandHandler(ApplicationContext _context) : IRequestHandler<CreateOperatorCommand, ErrorOr<int>>
    {
        public async Task<ErrorOr<int>> Handle(CreateOperatorCommand request, CancellationToken cancellationToken)
        {
            var newOperator = new Operator { Name = request.Name };
            await _context.Set<Operator>()
                .AddAsync(newOperator, cancellationToken);

            if (await _context.SaveChangesAsync(cancellationToken) > 0)
                return newOperator.Id;

            return 0;
        }
    }
}
