using Ivy.Connections;

namespace Acme.InternalProject.Connections.Ivytest;

public class IvytestConnection : IConnection
{
    public string GetContext(string connectionPath)
    {
        var connectionFile = nameof(IvytestConnection) + ".cs";
        var contextFactoryFile = nameof(IvytestContextFactory) + ".cs";
        var files = Directory.GetFiles(connectionPath, "*.*", SearchOption.TopDirectoryOnly)
            .Where(f => !f.EndsWith(connectionFile) && !f.EndsWith(contextFactoryFile))
            .Select(File.ReadAllText)
            .ToArray();
        return string.Join(Environment.NewLine, files);
    }

    public string GetName() => nameof(Ivytest);

    public string GetNamespace() => typeof(IvytestConnection).Namespace;
    
    public string GetConnectionType() => "EntityFramework.Sqlite";
    
    public ConnectionEntity[] GetEntities()
    {
        return typeof(IvytestContext)
            .GetProperties()
            .Where(e => e.PropertyType.IsGenericType && e.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
            .Select(e => new ConnectionEntity(e.PropertyType.GenericTypeArguments[0].Name, e.Name))
            .ToArray();
    }

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IvytestContextFactory>();
    }
}