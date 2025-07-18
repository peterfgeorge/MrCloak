using System;
using Object = UnityEngine.Object;

namespace MrCloak.Utilities.Object_Pooling
{
    [Serializable]
    public class PoolItem<T> : IEquatable<PoolItem<T>> where T : Object
    {
        public UnityObjectPool<T> Pool;
        public readonly T Item;

        public PoolItem(UnityObjectPool<T> pool, T instance)
        {
            Pool = pool;
            Item = instance;
        }

        public bool Equals(PoolItem<T> other)
        {
            return other != null && other.Item != null && Item != null && Item.GetInstanceID() == other.Item.GetInstanceID();
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            return Equals((PoolItem<T>)obj);
        }

        public override int GetHashCode() => Item != null ? Item.GetInstanceID() : -1;
        public static bool operator ==(PoolItem<T> left, PoolItem<T> right) { return Equals(left, right); }
        public static bool operator !=(PoolItem<T> left, PoolItem<T> right) { return !Equals(left, right); }
    }
}
