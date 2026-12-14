using System;

using FluentAssertions;

using NUnit.Framework;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios that chain the string transformation extensions in
    /// <see cref="StringExtensions"/> together, exercising the composed behaviour that a consumer
    /// obtains when several transformations are applied to the same value.
    /// </summary>
    [TestFixture]
    public sealed class StringTransformationTests
    {
        [Test]
        public void GivenADiacriticBearingName_WhenRemovingDiacriticsAndConvertingToSentence_ThenAPlainSentenceIsProduced()
        {
            string source = "Bulevardul_Incandescenței";

            string result = source.RemoveDiacritics().ToSentence();

            result.Should().Be("Bulevardul Incandescentei");
        }

        [Test]
        public void GivenAPunctuatedPhrase_WhenRemovingPunctuationAndInvertingCase_ThenPunctuationFreeInvertedTextIsProduced()
        {
            string source = "Praise the Sun!";

            string result = source.RemovePunctuation().InvertCase()!;

            result.Should().Be("pRAISE THE sUN");
        }

        [Test]
        public void GivenATemplateWithRepeatedPlaceholders_WhenReplacingTheFirstPlaceholderAndTruncating_ThenTheExpectedFragmentIsProduced()
        {
            string source = "Glory to {Nation}! Glory to {Nation}!";

            string result = source.ReplaceFirst("{Nation}", "Nucilandia").Truncate(16);

            result.Should().Be("Glory to Nucilan");
        }

        [Test]
        public void GivenAShortFragment_WhenRepeatingAndReversing_ThenTheReversedRepetitionIsProduced()
        {
            string result = "ab".Repeat(3).Reverse();

            result.Should().Be("bababa");
        }

        [Test]
        public void GivenATextWithSurrogatePairs_WhenReversingAndTruncating_ThenNoPartialSurrogateRemains()
        {
            string source = "a🎮b🎯c";

            string result = source.Reverse().Truncate(4);

            result.Should().Be("c🎯b");
        }

        [Test]
        public void GivenAnIdentifier_WhenExpandingToASentenceAndConvertingToTitleCase_ThenAReadableLabelIsProduced()
        {
            string source = "customer_account_balance";

            string result = source.ToSentence().ToTitleCase();

            result.Should().Be("Customer Account Balance");
        }

        [Test]
        public void GivenAMixedContentDocument_WhenStrippingNoise_ThenOnlyNonPunctuationContentSurvives()
        {
            string source = "e=mc² — Albert Einstein (1905)";

            string result = source.RemovePunctuation().RemoveDiacritics();

            result.Should().Be("e=mc²  Albert Einstein 1905");
        }

        [Test]
        public void GivenANullSource_WhenRemovingDiacritics_ThenAnArgumentNullExceptionIsThrown()
        {
            string? source = null;

            Action act = () => source!.RemoveDiacritics();

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void GivenAnEmptySource_WhenConvertingToASentence_ThenAnArgumentOutOfRangeExceptionIsThrown()
        {
            Action act = () => string.Empty.ToSentence();

            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void GivenAReplacementOfEmptyText_WhenReplacingTheFirstOccurrence_ThenAnArgumentExceptionIsThrown()
        {
            Action act = () => "Praise the Sun!".ReplaceFirst(string.Empty, "!");

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void GivenAnExcessiveRepeatCount_WhenRepeatingAString_ThenAnArgumentOutOfRangeExceptionIsThrown()
        {
            Action act = () => "n".Repeat(int.MaxValue);

            act.Should().Throw<ArgumentOutOfRangeException>();
        }
    }
}
