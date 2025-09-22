using recharges_api.Application.Features.Operators.Commands.CreateOperator;
using recharges_api.Application.Features.Operators.Queries.GetOperators;

namespace recharges_api.Endpoints
{
    public static class OperatorsEndpoints
    {
        public static void MapOperatorsEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("operators");

            group.MapGet("getOperators", Get);
            group.MapPost("createOperator", Create);
        }

        private static async Task<ErrorOr<List<OperatorDto>>> Get(IMediator sender, CancellationToken cancellationToken)
            => await sender.Send(new GetOperatorsQuery(), cancellationToken);

        private static async Task<ErrorOr<int>> Create(CreateOperatorCommand command, IMediator sender, CancellationToken cancellationToken)
            => await sender.Send(command, cancellationToken);
    }
}
