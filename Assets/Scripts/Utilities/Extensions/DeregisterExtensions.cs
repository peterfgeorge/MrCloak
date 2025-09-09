using System;
using UnityEngine;

namespace MrCloak.Utilities.Extensions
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