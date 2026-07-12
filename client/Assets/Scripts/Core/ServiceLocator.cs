using System;
using System.Collections.Generic;

namespace Game.Core
{
    /// <summary>
    /// Minimal service registry used instead of scattering singletons. GameBootstrap
    /// constructs and registers every gameplay service once at startup; everything
    /// else (states, UI controllers) resolves what it needs from here.
    /// </summary>
    public class ServiceLocator
    {
        private readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        public void Register<T>(T service) where T : class
        {
            _services[typeof(T)] = service;
        }

        public T Get<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var service))
            {
                return (T)service;
            }
            throw new InvalidOperationException($"Service '{typeof(T).Name}' has not been registered.");
        }
    }
}
