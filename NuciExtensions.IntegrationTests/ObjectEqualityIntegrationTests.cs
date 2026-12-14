using System;
using System.Collections.Generic;

using FluentAssertions;

using NUnit.Framework;

using NuciExtensions.IntegrationTests.Helpers;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios for structural inequality across reference, value and nullable operands,
    /// including operands produced by the serialisation extensions.
    /// </summary>
    [TestFixture]
    public sealed class ObjectEqualityIntegrationTests
    {
        [Test]
        public void GivenStructurallyEqualObjects_WhenComparingThem_ThenTheyAreNotDifferent()
        {
            DummyTestObject first = new() { StringProperty = "Minecraft", IntProperty = 4 };
            DummyTestObject second = new() { StringProperty = "Minecraft", IntProperty = 4 };

            first.NotEquals(second).Should().BeFalse();
        }

        [Test]
        public void GivenObjectsThatDifferInOneProperty_WhenComparingThem_ThenTheyAreDifferent()
        {
            DummyTestObject first = new() { StringProperty = "Minecraft", IntProperty = 4 };
            DummyTestObject second = new() { StringProperty = "Terraria", IntProperty = 4 };

            first.NotEquals(second).Should().BeTrue();
        }

        [Test]
        public void GivenAnObjectAndItsDeserialisedCopy_WhenComparingThem_ThenTheyAreEqual()
        {
            DummyTestObject original = new() { StringProperty = "Solaire of Astora", IntProperty = 613 };

            DummyTestObject? restored = original.ToJson().FromJson<DummyTestObject>();

            restored.Should().NotBeNull();
            original.NotEquals(restored).Should().BeFalse();
        }

        [Test]
        public void GivenNullableValueTypes_WhenComparingThem_ThenNullsAndValuesAreDistinguished()
        {
            int? present = 42;
            int? absent = null;

            present.NotEquals(null).Should().BeTrue();
            absent.NotEquals(null).Should().BeFalse();
            present.NotEquals(42).Should().BeFalse();
        }

        [Test]
        public void GivenCollections_WhenComparingThemByReferenceEquality_ThenDistinctInstancesAreDifferent()
        {
            List<string> first = ["Minecraft", "Terraria"];
            List<string> second = ["Minecraft", "Terraria"];

            first.NotEquals(second).Should().BeTrue();
        }

        [Test]
        public void GivenTheSameReference_WhenComparingItWithItself_ThenItIsNotDifferent()
        {
            DummyTestObject subject = new() { StringProperty = "Minecraft", IntProperty = 4 };

            subject.NotEquals(subject).Should().BeFalse();
        }
    }
}
