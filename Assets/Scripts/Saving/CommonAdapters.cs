using System;
using Unity.Serialization.Json;

namespace Saving
{
    public class CommonAdapters
    {
        private class TimeSpanAdapter : IJsonAdapter<TimeSpan>
        {
            public void Serialize(in JsonSerializationContext<TimeSpan> context, TimeSpan value) => context.Writer.WriteValue(value.Ticks);
            public TimeSpan Deserialize(in JsonDeserializationContext<TimeSpan> context) => new(context.SerializedValue.AsInt64());
        }
        private class DateTimeAdapter : IJsonAdapter<DateTime>
        {
            public void Serialize(in JsonSerializationContext<DateTime> context, DateTime value) => context.Writer.WriteValue(value.Ticks);
            public DateTime Deserialize(in JsonDeserializationContext<DateTime> context) => new(context.SerializedValue.AsInt64());
        }
    }
}