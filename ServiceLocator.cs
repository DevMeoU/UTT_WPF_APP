using System;
using System.Collections.Concurrent;

namespace SalesManagerApp
{
    public static class ServiceLocator
    {
        private static readonly ConcurrentDictionary<Type, object> _services = new();

        public static void Register<T>(T instance) where T : class
        {
            _services[typeof(T)] = instance!;
        }

        public static T Resolve<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var inst))
                return (T)inst!;
            throw new InvalidOperationException($"Service {typeof(T)} not registered");
        }
    }
}
