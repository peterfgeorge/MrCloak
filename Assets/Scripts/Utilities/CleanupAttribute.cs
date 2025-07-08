using System;
using BeardPhantom.RuntimeTypeCache;
using JetBrains.Annotations;

namespace Utilities
{
    [TypeCacheTarget, MeansImplicitUse]
    public class CleanupAttribute : Attribute
    {
        
    }
}