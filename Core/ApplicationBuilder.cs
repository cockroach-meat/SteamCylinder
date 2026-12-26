namespace SteamCylinder.Core;

public class ApplicationBuilder
{
    public ServiceLocator Services { get; } = new();

    public ApplicationBuilder AddHttpClient()
    {
        Services.AddSingletonService<IHttpClient>(new HttpClientProxy(new HttpClient()));
        return this;
    }

    public Application Build()
    {
        Services.InitializeSingletonServices();
        return new Application(Services);
    }
}
