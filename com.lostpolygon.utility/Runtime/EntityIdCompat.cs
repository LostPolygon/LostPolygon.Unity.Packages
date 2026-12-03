#if UNITY_6000_4_OR_NEWER
#define USE_ENTITY_ID
#endif

using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace LostPolygon.Unity.Utility {
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Size = 8)]
    public struct EntityIdCompat : IEquatable<EntityIdCompat>, IComparable<EntityIdCompat>, IFormattable {
#if USE_ENTITY_ID
        [SerializeField]
        private EntityId _id;
#else
        [SerializeField]
        private int _id;
#endif

#if USE_ENTITY_ID
        public static EntityIdCompat None { get; } = new(EntityId.None);

        public bool IsNone => _id == EntityId.None;

        private EntityIdCompat(EntityId entityId) {
            _id = entityId;
        }

        public static implicit operator EntityId(EntityIdCompat entityIdCompat) {
            return entityIdCompat._id;
        }
#else
        public static EntityIdCompat None { get; } = new(0);

        public bool IsNone => _id == 0;

        private EntityIdCompat(int instanceId) {
            _id = instanceId;
        }

        public static implicit operator int(EntityIdCompat entityIdCompat) {
            return entityIdCompat._id;
        }
#endif

        public static EntityIdCompat FromObject(UnityEngine.Object unityObject) {
#if USE_ENTITY_ID
            return new EntityIdCompat(unityObject.GetEntityId());
#else
            return new EntityIdCompat(unityObject.GetInstanceID());
#endif
        }

        public bool Equals(EntityIdCompat other) {
            return _id.Equals(other._id);
        }

        public int CompareTo(EntityIdCompat other) {
            return _id.CompareTo(other._id);
        }

        public string ToString(string format) {
            // ReSharper disable once InvocationIsCultureSensitive
            return _id.ToString(format);
        }

        public string ToString(string format, IFormatProvider formatProvider) {
            return _id.ToString(format, formatProvider);
        }
        
        public override bool Equals(object obj) {
            return obj is EntityIdCompat other && Equals(other);
        }

        public override string ToString() {
            return _id.ToString();
        }

        public override int GetHashCode() {
            return _id.GetHashCode();
        }
        
        public static bool operator ==(EntityIdCompat left, EntityIdCompat right) => left.Equals(right);

        public static bool operator !=(EntityIdCompat left, EntityIdCompat right) => !left.Equals(right);
    }

    public static class EntityIdExtensions {
        public static EntityIdCompat GetEntityIdCompat(this UnityEngine.Object unityObject) {
            return EntityIdCompat.FromObject(unityObject);
        }
    }
}
