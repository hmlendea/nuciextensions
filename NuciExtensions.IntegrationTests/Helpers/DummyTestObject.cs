using System;

namespace NuciExtensions.IntegrationTests.Helpers
{
    /// <summary>
    /// A value object with structural equality, used to assert that JSON serialisation and
    /// deserialisation round-trips without losing state.
    /// </summary>
    internal sealed class DummyTestObject : IEquatable<DummyTestObject>
    {
        public string StringProperty { get; set; } = string.Empty;

        public int IntProperty { get; set; }

        public bool Equals(DummyTestObject? other)
        {
            if (other is null)
            {
                return false;
            }

            return
                string.Equals(StringProperty, other.StringProperty, StringComparison.Ordinal) &&
                IntProperty == other.IntProperty;
        }

        public override bool Equals(object? obj) => Equals(obj as DummyTestObject);

        public override int GetHashCode() => HashCode.Combine(StringProperty, IntProperty);
    }
}
