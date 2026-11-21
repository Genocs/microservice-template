using System.ComponentModel;
using Genocs.Common.Dependency;

namespace Genocs.Microservice.Template.Application.Catalog.Brands;

public interface IBrandGeneratorJob : IScopedDependency
{
    [DisplayName("Generate Random Brand example job on Queue notDefault")]
    Task GenerateAsync(int nSeed, CancellationToken cancellationToken);

    [DisplayName("Removes all random brands created example job on Queue notDefault")]
    Task CleanAsync(CancellationToken cancellationToken);
}
