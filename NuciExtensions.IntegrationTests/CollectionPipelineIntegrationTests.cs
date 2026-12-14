using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using FluentAssertions;

using NUnit.Framework;

using NuciExtensions.IntegrationTests.Helpers;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios that move data between the list operations and the enumerable
    /// operations, verifying that elements survive shuffled, popped and sampled pipelines.
    /// </summary>
    [TestFixture]
    public sealed class CollectionPipelineIntegrationTests
    {
        private static readonly string[] GameCollection =
        [
            "Dark Souls III",
            "Minecraft",
            "Terraria",
            "Among Us",
            "Narivia",
            "SokoGrump",
        ];

        [Test]
        public void GivenAList_WhenShufflingAndSampling_ThenTheSampledElementBelongsToTheOriginalList()
        {
            List<string> source = [.. GameCollection];

            IList<string> shuffled = source.Shuffle();
            string sampled = shuffled.GetRandomElement(new Random(613));

            GameCollection.Should().Contain(sampled);
            shuffled.Should().BeEquivalentTo(source);
            source.Should().Equal(GameCollection);
        }

        [Test]
        public void GivenAShuffledList_WhenPoppingEveryElement_ThenThePoppedSequenceRecoversTheOriginalCollection()
        {
            List<string> source = [.. GameCollection];
            IList<string> shuffled = source.Shuffle();
            List<string> popped = [];

            while (!shuffled.IsEmpty())
            {
                popped.Add(shuffled.Pop());
            }

            popped.Should().BeEquivalentTo(GameCollection);
            shuffled.Should().BeEmpty();
        }

        [Test]
        public void GivenACollection_WhenSamplingFromAConcurrentCall_ThenTheResultIsAlwaysAMember()
        {
            ConcurrentBag<string> sampledElements = [];

            Parallel.For(0, 64, _ => sampledElements.Add(GameCollection.GetRandomElement()));

            sampledElements.Should().OnlyContain(element => GameCollection.Contains(element));
        }

        [Test]
        public void GivenALargeCollection_WhenGettingDuplicates_ThenEachDuplicateIsYieldedOnce()
        {
            List<string> source = [.. GameCollection, "Minecraft", "Terraria", "Minecraft", "Narivia"];

            IEnumerable<string> duplicates = source.GetDuplicates();

            duplicates.Should().BeEquivalentTo(["Minecraft", "Terraria", "Narivia"]);
            source.Should().HaveCount(GameCollection.Length + 4);
        }

        [Test]
        public void GivenASinglePassSequence_WhenCheckingEmptinessAndSampling_ThenTheSequenceIsEnumeratedAtMostTwice()
        {
            TrackingEnumerable<string> collection = new(GameCollection);

            bool isEmpty = collection.IsEmpty();
            string sampled = collection.GetRandomElement(new Random(613));

            isEmpty.Should().BeFalse();
            GameCollection.Should().Contain(sampled);
            collection.EnumerationCount.Should().BeLessThanOrEqualTo(2);
            collection.DisposeCount.Should().BeGreaterThan(0);
        }

        [Test]
        public void GivenAnIndexedSequenceOfHugeSize_WhenGettingARandomElement_ThenAnElementIsReturnedWithoutEnumeration()
        {
            UnboundedReadOnlyList<string> collection = new(1_000_000, index => $"element-{index}");

            string sampled = collection.GetRandomElement(new Random(42));

            sampled.Should().StartWith("element-");
        }

        [Test]
        public void GivenAnEmptyList_WhenShufflingAndPopping_ThenThePopThrows()
        {
            List<string> source = [];

            IList<string> shuffled = source.Shuffle();
            Action act = () => shuffled.Pop();

            act.Should().Throw<InvalidOperationException>();
        }

        [Test]
        public void GivenANullCollection_WhenCheckingEmptiness_ThenIsNullOrEmptyReturnsTrueButIsEmptyThrows()
        {
            IEnumerable<string>? collection = null;

            EnumerableExt.IsNullOrEmpty(collection).Should().BeTrue();

            Action act = () => collection!.IsEmpty();

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void GivenAPopulatedSequence_WhenCheckingEmptiness_ThenBothFlavoursAgree()
        {
            IEnumerable<string> collection = GameCollection;

            collection.IsEmpty().Should().BeFalse();
            EnumerableExt.IsNullOrEmpty(collection).Should().BeFalse();
        }
    }
}
