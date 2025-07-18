using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MrCloak.Utilities.Object_Pooling
{
    [Serializable]
    public class PrefabPool<T> : UnityObjectPool<T> where T : Component
    {
        public T prefab;

        protected override bool DeactivateInstanceOnSeed => true;

        public override T CreateInstance()
        {
            return Object.Instantiate(prefab);
        }

        public override void ActivateInstance(PoolItem<T> item)
        {
            item.Item.gameObject.SetActive(true);
        }

        public override void DeactivateInstance(PoolItem<T> item)
        {
            item.Item.gameObject.SetActive(false);
        }

        public override void DestroyInstance(PoolItem<T> item)
        {
            Object.Destroy(item.Item.gameObject);
        }
    }
}
