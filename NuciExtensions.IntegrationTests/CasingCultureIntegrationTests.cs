using System.Collections.Generic;
using System.Globalization;

using FluentAssertions;

using NUnit.Framework;

using NuciExtensions.IntegrationTests.Helpers;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// Scenarios that verify the casing extensions produce identical results under every culture,
    /// including cultures whose casing rules differ from the invariant ones, and that the casing
    /// family composes coherently.
    /// </summary>
    [TestFixture]
    public sealed class CasingCultureIntegrationTests
    {
        private static readonly string[] CultureSensitiveSamples =
        [
            "iki",
            "IKI",
            "i",
            "I",
            "\u0130stanbul",
            "D\u0130YARBAKIR",
            "Praise the Sun!",
            "silent_whisper",
        ];

        private static readonly string[] Cultures =
        [
            "tr-TR",
            "az-AZ",
            "lt-LT",
            "de-DE",
            "en-US",
            "ro-RO",
        ];

        [Test]
        public void GivenCultureSensitiveSamples_WhenApplyingTheCasingFamilyUnderAnyCulture_ThenTheInvariantResultIsProduced()
        {
            foreach (string sample in CultureSensitiveSamples)
            {
                string[] expected = ComputeInvariantResults(sample);

                foreach (string cultureName in Cultures)
                {
                    using (new CultureScope(cultureName))
                    {
                        AssertCasingFamilyMatches(sample, expected, cultureName);
                    }
                }
            }
        }

        [Test]
        public void GivenATurkishDottedCapitalI_WhenInvertingCaseAndConvertingToTitleCase_ThenTheInvariantResultIsProduced()
        {
            using (new CultureScope("tr-TR"))
            {
                "Istanbul".InvertCase().Should().Be("iSTANBUL");
                "iki".ToTitleCase().Should().Be("Iki");
            }
        }

        [Test]
        public void GivenAWordBoundaryIdentifier_WhenConvertingToSnakeThenTitleCase_ThenWordBoundariesAreRespected()
        {
            string source = "CustomerAccountBalance";

            string snake = source.ToSnakeCase();
            string title = snake.ToTitleCase();

            snake.Should().Be("CustomerAccountBalance");
            title.Should().Be("Customeraccountbalance");
        }

        [Test]
        public void GivenASentenceWithCapitalisedWords_WhenConvertingToSnakeCase_ThenOnlyWhitespaceBecomesSeparators()
        {
            string result = "Glory To Nucilandia!".ToSnakeCase();

            result.Should().Be("Glory_To_Nucilandia");
        }

        [Test]
        public void GivenASpacedPhrase_WhenConvertingToUpperSnakeAndThenLowerSnake_ThenSeparatorsAreDroppedBySnakeCase()
        {
            string source = "praise the sun";

            string upper = source.ToUpperSnakeCase();
            string lower = upper.ToLowerSnakeCase();

            upper.Should().Be("PRAISE_THE_SUN");
            lower.Should().Be("praisethesun");
        }

        private static string[] ComputeInvariantResults(string sample)
        {
            using (new CultureScope(CultureInfo.InvariantCulture))
            {
                return
                [
                    sample.InvertCase(),
                    sample.ToTitleCase(),
                    sample.ToSentenceCase(),
                    sample.ToSnakeCase(),
                    sample.ToUpperSnakeCase(),
                    sample.ToLowerSnakeCase(),
                ];
            }
        }

        private static void AssertCasingFamilyMatches(string sample, IReadOnlyList<string> expected, string cultureName)
        {
            string[] actual =
            [
                sample.InvertCase(),
                sample.ToTitleCase(),
                sample.ToSentenceCase(),
                sample.ToSnakeCase(),
                sample.ToUpperSnakeCase(),
                sample.ToLowerSnakeCase(),
            ];

            actual.Should().Equal(expected, "the casing result must not depend on the {0} culture", cultureName);
        }
    }
}
