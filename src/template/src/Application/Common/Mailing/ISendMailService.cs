using Genocs.Common.Dependency;

namespace Genocs.Microservice.Template.Application.Common.Mailing;

public interface ISendMailService : ITransientDependency
{
    Task SendAsync(MailRequest request, CancellationToken cancellationToken = default);
}