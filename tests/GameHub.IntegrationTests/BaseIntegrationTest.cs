namespace GameHub.IntegrationTests;

[Collection(nameof(ControllersIntegrationTestCollection))]
public abstract class BaseIntegrationTest
{
    protected readonly HttpClient Client;

    protected BaseIntegrationTest(IntegrationTestFactory factory)
    {
        Client = factory.CreateClient();
    }
}
