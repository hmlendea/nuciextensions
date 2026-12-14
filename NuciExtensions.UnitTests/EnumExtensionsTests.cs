using System;

using NUnit.Framework;

using NuciExtensions.UnitTests.Helpers;

namespace NuciExtensions.UnitTests
{
    [TestFixture]
    public sealed class EnumExtensionsTests
    {
        [Test]
        public void GivenAnEnumerationValueWithADisplayName_WhenGettingTheDisplayName_ThenTheConfiguredNameIsReturned()
            => Assert.That(
                DummyDisplayEnum.ValueWithDisplayName.GetDisplayName(),
                Is.EqualTo("Praise the Sun!"));

        [Test]
        [TestCase(DummyDisplayEnum.ValueWithDisplayName, "Praise the Sun!")]
        [TestCase(DummyDisplayEnum.ValueWithoutDisplayName, nameof(DummyDisplayEnum.ValueWithoutDisplayName))]
        [TestCase(DummyDisplayEnum.ValueWithEmptyDisplayName, nameof(DummyDisplayEnum.ValueWithEmptyDisplayName))]
        public void GivenAnEnumerationValue_WhenGettingTheDisplayName_ThenTheExpectedNameIsReturned_Parameterised(
            DummyDisplayEnum value, string expected)
            => Assert.That(value.GetDisplayName(), Is.EqualTo(expected));

        [Test]
        public void GivenAnEnumerationValueWithoutADisplayName_WhenGettingTheDisplayName_ThenTheValueNameIsReturned()
            => Assert.That(
                DummyDisplayEnum.ValueWithoutDisplayName.GetDisplayName(),
                Is.EqualTo(nameof(DummyDisplayEnum.ValueWithoutDisplayName)));

        [Test]
        public void GivenAnEnumerationValueWithAnEmptyDisplayName_WhenGettingTheDisplayName_ThenTheValueNameIsReturned()
            => Assert.That(
                DummyDisplayEnum.ValueWithEmptyDisplayName.GetDisplayName(),
                Is.EqualTo(nameof(DummyDisplayEnum.ValueWithEmptyDisplayName)));

        [Test]
        public void GivenANullEnumerationValue_WhenGettingTheDisplayName_ThenAnArgumentNullExceptionIsThrown()
        {
            Enum? value = null;

            Assert.That(
                () => value!.GetDisplayName(),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GivenAnUndefinedEnumerationValue_WhenGettingTheDisplayName_ThenAnArgumentExceptionIsThrown()
        {
            DummyDisplayEnum value = (DummyDisplayEnum)613;

            Assert.That(
                () => value.GetDisplayName(),
                Throws.TypeOf<ArgumentException>());
        }

        [TestCase(613)]
        [TestCase(1_000_000)]
        [TestCase(int.MaxValue)]
        public void GivenAnUndefinedEnumerationValue_WhenGettingTheDisplayName_ThenAnArgumentExceptionIsThrown_Parameterised(
            int rawValue)
        {
            DummyDisplayEnum value = (DummyDisplayEnum)rawValue;

            Assert.That(
                () => value.GetDisplayName(),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GivenAnUndefinedEnumerationValue_WhenGettingTheDisplayName_ThenTheExceptionNamesTheValueParameter()
        {
            DummyDisplayEnum value = (DummyDisplayEnum)613;

            ArgumentException? exception = Assert.Throws<ArgumentException>(
                () => value.GetDisplayName());

            Assert.That(exception!.ParamName, Is.EqualTo("value"));
        }

        [Test]
        public void GivenADefinedEnumerationValue_WhenGettingTheDisplayName_ThenTheResultIsNeverNull()
            => Assert.That(DummyDisplayEnum.ValueWithoutDisplayName.GetDisplayName(), Is.Not.Null);

        [Test]
        public void GivenAnEnumerationValueWithADisplayName_WhenGettingTheDisplayNameTwice_ThenTheSameNameIsReturned()
        {
            string first = DummyDisplayEnum.ValueWithDisplayName.GetDisplayName();
            string second = DummyDisplayEnum.ValueWithDisplayName.GetDisplayName();

            Assert.That(second, Is.EqualTo(first));
        }
    }
}