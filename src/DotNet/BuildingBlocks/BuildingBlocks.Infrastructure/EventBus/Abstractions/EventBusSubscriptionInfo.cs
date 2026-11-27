using System.Text.Json;
#if NET8_0_OR_GREATER
using System.Text.Json.Serialization.Metadata;
#endif

namespace BuildingBlocks.Infrastructure.EventBus.Abstractions;

public class EventBusSubscriptionInfo
{
    public Dictionary<string, Type> EventTypes { get; } = new();

    public Dictionary<Type, HashSet<Type>> HandlerTypes { get; } = new();

    public JsonSerializerOptions JsonSerializerOptions { get; } = new(DefaultSerializerOptions);

    internal static readonly JsonSerializerOptions DefaultSerializerOptions = CreateDefaultSerializerOptions();

    private static JsonSerializerOptions CreateDefaultSerializerOptions()
    {
#if NET8_0_OR_GREATER
        return new JsonSerializerOptions
        {
            TypeInfoResolver = JsonSerializer.IsReflectionEnabledByDefault
                ? CreateDefaultTypeResolver()
                : JsonTypeInfoResolver.Combine()
        };
#else
        return new JsonSerializerOptions();
#endif
    }

#if NET8_0_OR_GREATER
#pragma warning disable IL2026
#pragma warning disable IL3050
    private static IJsonTypeInfoResolver CreateDefaultTypeResolver()
        => new DefaultJsonTypeInfoResolver();
#pragma warning restore IL3050
#pragma warning restore IL2026
#endif
}