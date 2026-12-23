using Soenneker.Bls.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Bls.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BlsOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IBlsOpenApiClientUtil _openapiclientutil;

    public BlsOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IBlsOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


