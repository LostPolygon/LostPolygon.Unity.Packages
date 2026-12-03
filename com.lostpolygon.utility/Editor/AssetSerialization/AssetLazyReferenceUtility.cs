using System;
using UnityEditor;
using Object = UnityEngine.Object;

namespace LostPolygon.Unity.Utility.Editor {
    public static class AssetLazyReferenceUtility {
        public static T GetInstance<T>(
            Func<T> loadFunc,
            ref EntityIdCompat cachedEntityId
        ) where T : Object {
            T instance;
            if (cachedEntityId.IsNone) {
                instance = loadFunc();
                cachedEntityId = instance == null ? EntityIdCompat.None : instance.GetEntityIdCompat();
                return instance;
            }

#if UNITY_6000_4_OR_NEWER
            instance = EditorUtility.EntityIdToObject(cachedEntityId) as T;
#else
            instance = EditorUtility.InstanceIDToObject((int)cachedEntityId) as T;
#endif
            if (instance != null)
                return instance;

            instance = loadFunc();
            cachedEntityId = instance == null ? EntityIdCompat.None : instance.GetEntityIdCompat();

            return instance;
        }
    }
}
