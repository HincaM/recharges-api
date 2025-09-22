using recharges_api.Application.Features.Recharges.Commands.AddRecharge;
using recharges_api.Application.Features.Recharges.Queries.GetResumeRecharges;

namespace recharges_api.Endpoints
{
    public static class RechargesEndpoints
    {
        public static void MapRechargesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("recharges");
            group.MapPost("addRecharge", Add);
            group.MapGet("getResumeRecharges", GetResume);
        }

        private static async Task<ErrorOr<bool>> Add(AddRechargeCommand command, IMediator sender, CancellationToken cancellationToken)
            => await sender.Send(command, cancellationToken);

        private static async Task<ErrorOr<List<ResumeRechargeDto>>> GetResume(IMediator sender, CancellationToken cancellationToken)
            => await sender.Send(new GetResumeRechargesQuery(), cancellationToken);
    }
}
