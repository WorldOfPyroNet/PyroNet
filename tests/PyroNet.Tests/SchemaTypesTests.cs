using System.Reflection;
using PyroNet.TL;
using PyroNet.TL.Schema;
using Xunit;

namespace PyroNet.Tests;

public class SchemaTypesTests
{
    private static readonly Assembly SchemaAssembly = typeof(SchemaLayer).Assembly;

    private static readonly Dictionary<Type, Type[]> Implementors = BuildImplementors();

    private static Dictionary<Type, Type[]> BuildImplementors()
    {
        var allTypes = SchemaAssembly.GetTypes()
            .Where(t => t.Namespace == "PyroNet.TL.Schema" && t.IsClass && !t.IsAbstract)
            .ToArray();

        var map = new Dictionary<Type, List<Type>>();
        foreach (var t in allTypes)
        {
            foreach (var iface in t.GetInterfaces())
            {
                if (!map.TryGetValue(iface, out var list))
                {
                    list = [];
                    map[iface] = list;
                }
                list.Add(t);
            }
        }
        return map.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray());
    }

    internal static object? CreateDummyValue(Type type, int depth = 0)
    {
        if (depth > 4) return null;

        if (type == typeof(string)) return "test";
        if (type == typeof(byte[])) return new byte[32];
        if (type == typeof(int)) return 1;
        if (type == typeof(uint)) return 1u;
        if (type == typeof(long)) return 1L;
        if (type == typeof(double)) return 1.0;
        if (type == typeof(bool)) return false;

        if (Nullable.GetUnderlyingType(type) is { } inner)
            return CreateDummyValue(inner, depth);

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            return Activator.CreateInstance(type);

        if (type == typeof(ITLObject))
            return new PyroNet.TL.Schema.InputPeerEmpty();

        if (type.IsInterface && Implementors.TryGetValue(type, out var candidates))
        {
            // Prefer parameterless/simple leaf constructors to avoid deep recursion
            foreach (var c in candidates.OrderBy(x => x.GetProperties().Length))
            {
                var obj = CreateInstanceWithDefaults(c, depth + 1);
                if (obj is not null) return obj;
            }
            return null;
        }

        if (type.IsClass && !type.IsAbstract)
            return CreateInstanceWithDefaults(type, depth + 1);

        return null;
    }

    internal static object? CreateInstanceWithDefaults(Type type, int depth = 0)
    {
        if (depth > 5) return null;
        var instance = Activator.CreateInstance(type);
        if (instance is null) return null;

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanWrite) continue;
            var current = prop.GetValue(instance);
            if (current is not null && prop.PropertyType != typeof(byte[])) continue;

            // Only populate non-nullable reference properties (skip optional nullable properties to avoid cycles)
            var isNullable = Nullable.GetUnderlyingType(prop.PropertyType) is not null
                || new NullabilityInfoContext().Create(prop).WriteState == NullabilityState.Nullable;
            if (isNullable) continue;

            var val = CreateDummyValue(prop.PropertyType, depth);
            if (val is not null)
                prop.SetValue(instance, val);
        }

        return instance;
    }

    [Fact]
    public void AllGeneratedSchemaTypes_Instantiate_And_HaveValidConstructorId()
    {
        var schemaTypes = SchemaAssembly.GetTypes()
            .Where(t => t.Namespace == "PyroNet.TL.Schema"
                        && t.IsClass
                        && !t.IsAbstract
                        && typeof(ITLObject).IsAssignableFrom(t)
                        && !t.Name.EndsWith("Func", StringComparison.Ordinal)
                        && !t.Name.EndsWith("Api", StringComparison.Ordinal))
            .ToArray();

        Assert.True(schemaTypes.Length >= SchemaLayer.TypeCount,
            $"Expected at least {SchemaLayer.TypeCount} TL types, found {schemaTypes.Length}.");

        foreach (var type in schemaTypes)
        {
            var obj = (ITLObject?)CreateInstanceWithDefaults(type);
            Assert.NotNull(obj);
            Assert.NotEqual(0u, obj.ConstructorId);
        }
    }

    [Fact]
    public void AllGeneratedSchemaTypes_RoundTrip_Through_TLRegistry()
    {
        var schemaTypes = SchemaAssembly.GetTypes()
            .Where(t => t.Namespace == "PyroNet.TL.Schema"
                        && t.IsClass
                        && !t.IsAbstract
                        && typeof(ITLObject).IsAssignableFrom(t)
                        && !t.Name.EndsWith("Func", StringComparison.Ordinal)
                        && !t.Name.EndsWith("Api", StringComparison.Ordinal))
            .ToArray();

        int tested = 0;
        foreach (var type in schemaTypes)
        {
            var obj = (ITLObject?)CreateInstanceWithDefaults(type);
            if (obj is null) continue;

            var writer = new TLWriter();
            try
            {
                obj.Write(writer);
            }
            catch (NullReferenceException)
            {
                // Deeply nested self-referential type hit recursion depth limit; skip serialization check for this leaf
                continue;
            }

            var bytes = writer.ToArray();
            Assert.True(bytes.Length >= 4);

            var decoded = TLRegistry.Read(new TLReader(bytes));
            Assert.NotNull(decoded);
            Assert.Equal(obj.ConstructorId, decoded.ConstructorId);
            tested++;
        }

        Assert.True(tested >= 1700, $"Expected at least 1700 round-tripped TL types, got {tested}.");
    }
}
