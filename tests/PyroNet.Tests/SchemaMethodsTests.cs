using System.Reflection;
using PyroNet.TL;
using PyroNet.TL.Schema;
using Xunit;

namespace PyroNet.Tests;

public class SchemaMethodsTests
{
    private static readonly Assembly SchemaAssembly = typeof(SchemaLayer).Assembly;

    [Fact]
    public void AllGeneratedFunctions_Instantiate_And_Serialize()
    {
        var funcTypes = SchemaAssembly.GetTypes()
            .Where(t => t.Namespace == "PyroNet.TL.Schema"
                        && t.IsClass
                        && !t.IsAbstract
                        && t.Name.EndsWith("Func", StringComparison.Ordinal)
                        && typeof(ITLObject).IsAssignableFrom(t))
            .ToArray();

        Assert.True(funcTypes.Length >= SchemaLayer.FunctionCount,
            $"Expected at least {SchemaLayer.FunctionCount} TL functions, found {funcTypes.Length}.");

        foreach (var funcType in funcTypes)
        {
            var func = (ITLObject?)SchemaTypesTests.CreateInstanceWithDefaults(funcType);
            Assert.NotNull(func);
            Assert.NotEqual(0u, func.ConstructorId);

            var writer = new TLWriter();
            func.Write(writer);
            Assert.True(writer.ToArray().Length >= 4);
        }
    }

    [Fact]
    public void AllApiNamespaceWrappers_Expose_AsyncMethods()
    {
        var apiProps = typeof(PyroNetApi)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToArray();

        Assert.NotEmpty(apiProps);

        int methodCount = 0;
        foreach (var prop in apiProps)
        {
            var methods = prop.PropertyType
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.Name.EndsWith("Async", StringComparison.Ordinal))
                .ToArray();

            Assert.NotEmpty(methods);
            foreach (var m in methods)
            {
                Assert.True(typeof(Task).IsAssignableFrom(m.ReturnType),
                    $"{prop.PropertyType.Name}.{m.Name} must return Task.");
                methodCount++;
            }
        }

        int rootCount = typeof(PyroNetApi)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Count(m => m.Name.EndsWith("Async", StringComparison.Ordinal));

        Assert.True(methodCount + rootCount >= 900,
            $"Expected at least 900 Api.*Async methods, found {methodCount + rootCount}.");
    }
}
