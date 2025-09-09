using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace MrCloak.Utilities.Object_Pooling
{
    [Serializable]
    public abstract class UnityObjectPool<T> : IPool where T : Object
    {
        [NonSerialized]
        public Queue<PoolItem<T>> Pool = new();
        [NonSerialized]
        public HashSet<PoolItem<T>> Borrowed = new ();

        protected virtual bool DeactivateInstanceOnSeed => false;
        
        public abstract T CreateInstance();
        public abstract void ActivateInstance(PoolItem<T> item);
        public abstract void DeactivateInstance(PoolItem<T> item);
        public abstract void DestroyInstance(PoolItem<T> item);
        
        public PoolItem<T> SeedOne()
        {
            var item = new PoolItem<T>(this, CreateInstance());
            if(DeactivateInstanceOnSeed)
                DeactivateInstance(item);
            Pool.Enqueue(item);

            return item;
        }
        
        public IEnumerable<PoolItem<T>> SeedMany(int quantity)
        {
            for (var i = 0; i < quantity; i++)
                yield return SeedOne();
        }

        public PoolItem<T> Get()
        {
            if (Pool.Count == 0)
                SeedOne();
            var item = Pool.Dequeue();
            ActivateInstance(item);
            Borrowed.Add(item);
            return item;
        }

        public void Return(object item) => Return(item as PoolItem<T>);
        public void Return(PoolItem<T> item)
        {
            Borrowed.Remove(item);
            DeactivateInstance(item);
            Pool.Enqueue(item);
        }

        public void Clear()
        {
            foreach (var item in Pool)
            {
                DestroyInstance(item);
            }
            Pool.Clear();
        }
    }

    public interface IPool
    {
        public void Return(object item);
    }
}
