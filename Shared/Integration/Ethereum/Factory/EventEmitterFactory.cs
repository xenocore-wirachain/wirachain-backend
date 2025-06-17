using wirachain_backend.Shared.Application.Requests.Blockchain;
using wirachain_backend.Shared.Integration.Ethereum.Domain.Events;
using wirachain_backend.Shared.Integration.Ethereum.Domain.Factory;
using wirachain_backend.Shared.Integration.Ethereum.Events;

namespace wirachain_backend.Shared.Integration.Ethereum.Factory;

public class EventEmitterFactory : IEventEmitterFactory
{
    private readonly IServiceProvider _serviceProvider;

    private readonly Dictionary<string, Type> _emitterTypes = new()
    {
        {
            "GrantPermission", typeof(IEventEmitter<GrantPermissionRequest>)
        }
    };

    public EventEmitterFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public object CreateTyped(string eventName)
    {
        if (!_emitterTypes.TryGetValue(eventName, out var emitterType))
            throw new Exception($"No emitter found for event name {eventName}");
        return _serviceProvider.GetRequiredService(emitterType);
    }

    // Important. Review it.
    public IEventEmitter<T> Create<T>(string eventName)
    {
        return eventName switch
        {
            "GrantPermission" =>
                _serviceProvider.GetRequiredService<GrantPermissionEventEmitter>() as IEventEmitter<T> ??
                throw new InvalidCastException(
                    $"Emitter for {eventName} is not type of IEventEmitter<${typeof(T).Name}>"),
            _ => throw new Exception($"Unknown event name: {eventName}")
        };
    }

    public IEventEmitter Create(string eventName)
    {
        return eventName switch
        {
            "GrantPermission" => _serviceProvider.GetRequiredService<GrantPermissionEventEmitter>(),
            _ => throw new Exception($"Unknown event name: {eventName}")
        };
    }
}