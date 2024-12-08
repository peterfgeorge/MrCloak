using System;
using UnityEngine;

namespace Utilities
{
    public delegate void Deregister();
    public static class DeregisterExtensions
    {
        public static void AddTo(this Deregister deregisterEvent, MonoBehaviour bearer)
        {
            bearer.destroyCancellationToken.Register(new Action(deregisterEvent));
        }
    }
}