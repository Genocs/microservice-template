using Genocs.Common.Dependency;

namespace Genocs.Microservice.Template.Application.Common.Caching;

public interface ICacheKeyService : IScopedDependency
{
    public string GetCacheKey(string name, object id, bool includeTenantId = true);
}