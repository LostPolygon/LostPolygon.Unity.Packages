using System;
using System.Collections.Generic;
using System.Reflection;

namespace LostPolygon.Unity.Utility.Editor {
#if UNITY_6000_6_OR_NEWER
    [global::Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    public partial struct ReflectionWrapper {
        private static readonly Dictionary<string, Type> TypeNameToType = new();
        private static readonly Dictionary<Type, TypeMemberInfo> TypeMemberInfos = new();

        public static ReflectionWrapper Wrap(object instance) {
            return new ReflectionWrapper(instance);
        }

        public static ReflectionWrapper Wrap<T>() {
            return new ReflectionWrapper(typeof(T));
        }

        public static Type GetTypeFromAnyAssembly(string typeName) {
            if (TypeNameToType.TryGetValue(typeName, out Type type))
                return type;

            IReadOnlyList<Assembly> assemblies =
#if UNITY_6000_5_OR_NEWER
                UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
                AppDomain.CurrentDomain.GetAssemblies();
#endif
            foreach (Assembly assembly in assemblies) {
                type = assembly.GetType(typeName);
                if (type != null) {
                    TypeNameToType[typeName] = type;
                    return type;
                }
            }

            return null;
        }

        public static ReflectionWrapper GetWrappedTypeFromAnyAssembly(string typeName) {
            Type type = GetTypeFromAnyAssembly(typeName);
            if (type == null)
                throw new InvalidOperationException($"Type '{typeName}' not found");

            return Wrap(type);
        }
    }
}
