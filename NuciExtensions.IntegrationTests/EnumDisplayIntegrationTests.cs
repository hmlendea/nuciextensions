using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssertions;

using NUnit.Framework;

using NuciExtensions.IntegrationTests.Helpers;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios that resolve display names for enumeration members and assert the
    /// fallback chain from a configured display name to the member name.
    /// </summary>
    [TestFixture]
    public sealed class EnumDisplayIntegrationTests
    {
        [Test]
        public void GivenEnumerationMembers_WhenResolvingDisplayNames_ThenEachMemberFollowsTheFallbackChain()
        {
            DummyDisplayEnum.ValueWithDisplayName.GetDisplayName().Should().Be("Praise the Sun!");
            DummyDisplayEnum.ValueWithEmptyDisplayName.GetDisplayName().Should().Be("ValueWithEmptyDisplayName");
            DummyDisplayEnum.ValueWithoutDisplayName.GetDisplayName().Should().Be("ValueWithoutDisplayName");
        }

        [Test]
        public void GivenEveryEnumerationMember_WhenResolvingDisplayNames_ThenNoNameIsNull()
        {
            IEnumerable<string> displayNames = Enum
                .GetValues<DummyDisplayEnum>()
                .Select(value => value.GetDisplayName());

            displayNames.Should().OnlyContain(name => !string.IsNullOrEmpty(name));
        }

        [Test]
        public void GivenAnUndefinedEnumerationValue_WhenResolvingItsDisplayName_ThenAnArgumentExceptionIsThrown()
        {
            DummyDisplayEnum undefinedValue = (DummyDisplayEnum)613;

            Action act = () => undefinedValue.GetDisplayName();

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void GivenANullEnumerationValue_WhenResolvingItsDisplayName_ThenAnArgumentNullExceptionIsThrown()
        {
            Enum? nullValue = null;

            Action act = () => nullValue!.GetDisplayName();

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void GivenTheSameMember_WhenResolvingItsDisplayNameTwice_ThenTheResultIsStable()
        {
            string first = DummyDisplayEnum.ValueWithDisplayName.GetDisplayName();
            string second = DummyDisplayEnum.ValueWithDisplayName.GetDisplayName();

            first.Should().Be(second);
        }
    }
}
