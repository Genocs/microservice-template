using Genocs.Core.Domain.Entities.Auditing;

namespace Genocs.Microservice.Template.Application.Auditing;

public class GetApplicationAuditLogsRequest : IRequest<List<AuditDto>>;

public class GetApplicationAuditLogsRequestHandler : IRequestHandler<GetApplicationAuditLogsRequest, List<AuditDto>>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAuditService _auditService;

    public GetApplicationAuditLogsRequestHandler(ICurrentUser currentUser, IAuditService auditService)
        => (_currentUser, _auditService) = (currentUser, auditService);

    public Task<List<AuditDto>> Handle(GetApplicationAuditLogsRequest request, CancellationToken cancellationToken)
        => _auditService.GetUserTrailsAsync(_currentUser.GetUserId(), cancellationToken);
}