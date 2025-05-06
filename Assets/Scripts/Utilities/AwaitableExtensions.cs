using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Utilities
{
    public static class AwaitableExtensions
    {
        public static async Awaitable Delay(int milliseconds, bool returnToMainThread = true)
        {
            var timer = milliseconds / 1000f;
            while (timer > 0)
            {
                timer -= Time.unscaledDeltaTime;
                await Awaitable.NextFrameAsync();
            }
        }
        
        public static async Awaitable DelayTimeScaled(int milliseconds)
        {
            var timer = milliseconds / 1000f;
            while (timer > 0)
            {
                timer -= Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
        }
        
        public static async Awaitable Then(this Awaitable awaitable, Awaitable next)
        {
            await awaitable;
            await next;
        }
        public static async Awaitable Then(this Awaitable awaitable, Action next)
        {
            await awaitable;
            next();
        }
        
        public static Action AsAction(this Awaitable awaitable)
        {
            return awaitable.DontAwait;
        }
        
        public static async Awaitable WaitFor(this Awaitable awaitable, Func<bool> condition)
        {
            while (!condition())
                await Awaitable.NextFrameAsync();
            await awaitable;
        }
        
        public static async Awaitable WaitUntil(Func<bool> condition, CancellationToken cancellationToken)
        {
            while (!condition())
                await Awaitable.NextFrameAsync(cancellationToken);
        }

        public static TaskAwaiter GetAwaiter(this Tweener tweener)
        {
            return tweener.AsyncWaitForCompletion().GetAwaiter();
        }

        // public static TaskAwaiter GetAwaiter<T1, T2, T3>(this TweenerCore<T1, T2, T3> tweener) where T3 : struct, IPlugOptions
        // {
        //     return tweener.AsyncWaitForCompletion().GetAwaiter();
        // }
        
        public static async Awaitable WhenAll(CancellationToken cancellationToken, params Awaitable[] awaitables)
        {
            if (awaitables.Length == 0) return;
            var queue = new Queue<Awaitable>(awaitables);
            var exceptions = new List<Exception>();
            while (queue.TryDequeue(out var awaitable))
            {
                if (cancellationToken.IsCancellationRequested) throw new TaskCanceledException();
                try
                {
                    await awaitable;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    exceptions.Add(e);
                }
            }

            throw new AggregateException(exceptions);
        }
        
        public static async Awaitable WhenAll(params Awaitable[] awaitables)
        {
            var queue = new Queue<Awaitable>(awaitables);
            var exceptions = new List<Exception>();
            while (queue.TryDequeue(out var awaitable))
            {
                try
                {
                    await awaitable;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    exceptions.Add(e);
                }
            }

            throw new AggregateException(exceptions);
        }

        
        public static void DontAwait(this Awaitable awaitable)
        {
            
        }
    }
}
