using System.Reflection;

namespace DynamicQuery.Tests;

public static class TestHelper
{
    public static void AssertListEqual<T>(List<T> actual, List<T> expected)
    {
        if (actual.Count != expected.Count)
            Assert.Fail($"Liste boyutları eşleşmiyor. Actual: {actual.Count}, Expected: {expected.Count}");

        Assert.Multiple(() =>
        {
            for (int i = 0; i < expected.Count; i++)
            {
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (var prop in properties)
                {
                    var expectedValue = prop.GetValue(expected[i]);
                    var actualValue = prop.GetValue(actual[i]);
                    Assert.That(actualValue, Is.EqualTo(expectedValue), $"Index {i}, Property: {prop.Name}");
                }
            }
        });
    }
}