namespace ClinicSpace.Api.Tests.Infrastructure;

/// <summary>All integration tests share one app and test database, and run one after another.</summary>
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ClinicSpaceApiFactory>
{
    public const string Name = "API";
}
