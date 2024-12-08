using System;
using BeardPhantom.RuntimeTypeCache;
using JetBrains.Annotations;

namespace Saving.Attributes
{
    [MeansImplicitUse]
    [TypeCacheTarget]
    [AttributeUsage(AttributeTargets.Class)]
    public class MigrationAttribute : Attribute
    {
        
    }
}