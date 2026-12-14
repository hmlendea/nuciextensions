using System;

using FluentAssertions;

using NUnit.Framework;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios that round-trip values between <see cref="DateTime"/> and UNIX
    /// timestamps, exercising both directions of the conversion together.
    /// </summary>
    [TestFixture]
    public sealed class UnixTimeIntegrationTests
    {
        [Test]
        public void GivenAKnownInstant_WhenConvertingToUnixTimeAndBack_ThenTheOriginalInstantIsRecovered()
        {
            DateTime original = new(2001, 9, 11, 1, 46, 40, DateTimeKind.Utc);

            TimeSpan elapsed = DateTimeExtensions.GetElapsedUnixTime(original);
            DateTime restored = DateTimeExtensions.FromUnixTime(elapsed.TotalSeconds);

            restored.Should().Be(original);
        }

        [Test]
        [TestCase(1970, 1, 1, 0, 0, 0)]
        [TestCase(1989, 12, 25, 13, 30, 15)]
        [TestCase(2001, 9, 11, 1, 46, 40)]
        [TestCase(2024, 1, 1, 0, 0, 0)]
        [TestCase(2038, 1, 19, 3, 14, 7)]
        public void GivenARepresentativeInstant_WhenRoundTrippingThroughUnixTime_ThenTheInstantIsPreserved(
            int year, int month, int day, int hour, int minute, int second)
        {
            DateTime original = new(year, month, day, hour, minute, second, DateTimeKind.Utc);

            TimeSpan elapsed = DateTimeExtensions.GetElapsedUnixTime(original);
            DateTime restored = DateTimeExtensions.FromUnixTime(elapsed.TotalSeconds);

            restored.Should().Be(original);
        }

        [Test]
        public void GivenAnInstantWithMilliseconds_WhenRoundTrippingThroughUnixTime_ThenTheMillisecondIsPreserved()
        {
            DateTime original = new(2020, 5, 21, 13, 37, 42, 250, DateTimeKind.Utc);

            TimeSpan elapsed = DateTimeExtensions.GetElapsedUnixTime(original);
            DateTime restored = DateTimeExtensions.FromUnixTime(elapsed.TotalSeconds);

            restored.Should().Be(original);
        }

        [Test]
        public void GivenAnInstantWithAnUnspecifiedKind_WhenConvertingToUnixTime_ThenItIsTreatedAsUtc()
        {
            DateTime unspecified = new(2001, 9, 11, 0, 0, 0, DateTimeKind.Unspecified);
            DateTime utc = new(2001, 9, 11, 0, 0, 0, DateTimeKind.Utc);

            DateTimeExtensions.GetElapsedUnixTime(unspecified)
                .Should().Be(DateTimeExtensions.GetElapsedUnixTime(utc));
        }

        [Test]
        public void GivenAnInstantWithALocalKind_WhenConvertingToUnixTime_ThenItIsTreatedAsUtc()
        {
            DateTime local = new(2001, 9, 11, 0, 0, 0, DateTimeKind.Local);
            DateTime utc = new(2001, 9, 11, 0, 0, 0, DateTimeKind.Utc);

            DateTimeExtensions.GetElapsedUnixTime(local)
                .Should().Be(DateTimeExtensions.GetElapsedUnixTime(utc));
        }

        [Test]
        public void GivenTwoInstantsInChronologicalOrder_WhenComparingTheirElapsedUnixTimes_ThenTheOrderIsPreserved()
        {
            DateTime earlier = new(2012, 9, 5, 0, 0, 0, DateTimeKind.Utc);
            DateTime later = new(2020, 5, 21, 0, 0, 0, DateTimeKind.Utc);

            TimeSpan earlierElapsed = DateTimeExtensions.GetElapsedUnixTime(earlier);
            TimeSpan laterElapsed = DateTimeExtensions.GetElapsedUnixTime(later);

            laterElapsed.Should().BeGreaterThan(earlierElapsed);
        }

        [Test]
        public void GivenTheUnixEpoch_WhenConvertingToUnixTime_ThenZeroElapsedTimeIsProduced()
        {
            DateTime epoch = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            DateTimeExtensions.GetElapsedUnixTime(epoch).Should().Be(TimeSpan.Zero);
        }

        [Test]
        public void GivenAnInstantBeforeTheUnixEpoch_WhenConvertingToUnixTime_ThenAnArgumentOutOfRangeExceptionIsThrown()
        {
            DateTime beforeEpoch = new(1918, 12, 1, 0, 0, 0, DateTimeKind.Utc);

            Action act = () => DateTimeExtensions.GetElapsedUnixTime(beforeEpoch);

            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void GivenANegativeTimestamp_WhenConvertingFromUnixTime_ThenAnArgumentOutOfRangeExceptionIsThrown()
        {
            Action act = () => DateTimeExtensions.FromUnixTime(-1);

            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void GivenATimestampString_WhenConvertingFromUnixTime_ThenTheMatchingInstantIsProduced()
        {
            DateTime expected = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            DateTime actual = DateTimeExtensions.FromUnixTime("1704067200");

            actual.Should().Be(expected);
        }
    }
}
