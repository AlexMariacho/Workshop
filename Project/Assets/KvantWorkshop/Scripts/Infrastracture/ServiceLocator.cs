using System;
using System.Collections.Generic;
using UnityEngine;

namespace KvantWorkshop
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public static void Register<T>(T service)
        {
            var type = typeof(T);
            if (services.ContainsKey(type))
            {
                Debug.LogWarning($"[ServiceLocator] Service of type {type.Name} is already registered. Overwriting.");
            }
            services[type] = service;
        }

        public static T Get<T>()
        {
            var type = typeof(T);
            if (services.TryGetValue(type, out var service))
            {
                return (T)service;
            }

            Debug.LogError($"[ServiceLocator] Service of type {type.Name} not found.");
            return default;
        }

        public static void Unregister<T>()
        {
            var type = typeof(T);
            if (!services.ContainsKey(type))
            {
                Debug.LogWarning($"[ServiceLocator] Service of type {type.Name} was not registered.");
                return;
            }
            services.Remove(type);
        }
    }
}
