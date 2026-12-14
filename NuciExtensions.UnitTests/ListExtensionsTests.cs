using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using NUnit.Framework;

namespace NuciExtensions.UnitTests
{
    [TestFixture]
    public sealed class ListExtensionsTests
    {
        [Test]
        public void GivenAPopulatedList_WhenShuffling_ThenTheSameElementsAreReturned()
        {
            IList<int> collection = [4, 8, 16, 32, 42, 48, 64, 96];

            IList<int> shuffledCollection = collection.Shuffle();

            Assert.That(shuffledCollection, Is.EquivalentTo(collection));
            Assert.That(shuffledCollection, Is.Not.SameAs(collection));
        }

        [Test]
        [TestCase(new[] { 1, 2, 3, 4, 5 })]
        [TestCase(new[] { 10, 20, 30 })]
        [TestCase(new[] { 100 })]
        [TestCase(new[] { -1, -2, -3, -4 })]
        [TestCase(new[] { 1, 1, 2, 2, 3, 3 })]
        public void GivenAPopulatedList_WhenShuffling_ThenTheSameElementsAreReturned_Parameterised(int[] collection)
        {
            List<int> list = [.. collection];
            IList<int> shuffled = list.Shuffle();
            Assert.That(shuffled, Is.EquivalentTo(list));
            Assert.That(shuffled, Is.Not.SameAs(list));
        }

        [Test]
        public void GivenAPopulatedList_WhenShuffling_ThenTheCountIsPreserved()
        {
            IList<int> collection = [4, 8, 16, 32, 42, 48, 64, 96];

            IList<int> shuffledCollection = collection.Shuffle();

            Assert.That(shuffledCollection, Has.Count.EqualTo(collection.Count));
        }

        [Test]
        [TestCase(new[] { 1, 2, 3, 4, 5 })]
        [TestCase(new[] { 10, 20, 30 })]
        [TestCase(new[] { 100 })]
        [TestCase(new[] { -1, -2, -3, -4 })]
        [TestCase(new[] { 1, 1, 2, 2, 3, 3 })]
        public void GivenAPopulatedList_WhenShuffling_ThenTheCountIsPreserved_Parameterised(int[] collection)
        {
            List<int> list = [.. collection];
            IList<int> shuffled = list.Shuffle();
            Assert.That(shuffled, Has.Count.EqualTo(list.Count));
        }

        [Test]
        public void GivenANullList_WhenShuffling_ThenAnArgumentNullExceptionIsThrown()
        {
            IList<int>? collection = null;

            Assert.That(
                () => collection!.Shuffle(),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GivenAnEmptyList_WhenShuffling_ThenTheOriginalListIsReturned()
        {
            IList<int> collection = [];

            Assert.That(collection.Shuffle(), Is.SameAs(collection));
        }

        [Test]
        public void GivenASingleElementList_WhenShuffling_ThenTheElementIsReturned()
        {
            IList<int> collection = [42];

            Assert.That(collection.Shuffle(), Is.EqualTo(collection));
        }

        [Test]
        public void GivenAPopulatedList_WhenPopping_ThenTheLastElementIsRemoved()
        {
            IList<int> collection = [4, 8, 16, 42];
            IEnumerable<int> expectedCollection = [4, 8, 16];

            collection.Pop();

            Assert.That(collection, Is.EqualTo(expectedCollection));
        }

        [Test]
        [TestCase(new[] { 1, 2, 3 }, 3, new[] { 1, 2 })]
        [TestCase(new[] { 10, 20 }, 20, new[] { 10 })]
        [TestCase(new[] { 100 }, 100, new int[] { })]
        [TestCase(new[] { -1, -2, -3 }, -3, new[] { -1, -2 })]
        public void GivenAPopulatedList_WhenPopping_ThenTheLastElementIsRemoved_Parameterised(
            int[] initial, int expectedPopped, int[] expectedRemaining)
        {
            List<int> list = [.. initial];
            int popped = list.Pop();
            Assert.That(popped, Is.EqualTo(expectedPopped));
            Assert.That(list, Is.EqualTo(expectedRemaining));
        }

        [Test]
        public void GivenAPopulatedList_WhenPopping_ThenTheLastElementIsReturned()
        {
            IList<int> collection = [4, 8, 16, 42];

            int poppedElement = collection.Pop();

            Assert.That(poppedElement, Is.EqualTo(42));
        }

        [Test]
        [TestCase(new[] { 1, 2, 3 }, 3)]
        [TestCase(new[] { 10, 20 }, 20)]
        [TestCase(new[] { 100 }, 100)]
        [TestCase(new[] { -1, -2, -3 }, -3)]
        public void GivenAPopulatedList_WhenPopping_ThenTheLastElementIsReturned_Parameterised(
            int[] initial, int expectedPopped)
        {
            List<int> list = [.. initial];
            int popped = list.Pop();
            Assert.That(popped, Is.EqualTo(expectedPopped));
        }

        [Test]
        public void GivenAnEmptyList_WhenPopping_ThenAnInvalidOperationExceptionIsThrown()
        {
            IList<int> collection = [];

            Assert.That(
                () => collection.Pop(),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void GivenANullList_WhenPopping_ThenAnArgumentNullExceptionIsThrown()
        {
            IList<int>? collection = null;

            Assert.That(
                () => collection!.Pop(),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GivenMultipleThreads_WhenShuffling_ThenNoFailureOccursAndEveryElementIsPreserved()
        {
            const int TaskCount = 8;
            const int IterationsPerTask = 2_000;

            IList<int> source = [4, 8, 16, 32, 42, 48, 64, 96];
            int[] expected = [.. source];
            ConcurrentQueue<Exception> failures = [];
            ConcurrentQueue<int[]> results = [];

            Task[] tasks = new Task[TaskCount];

            for (int taskIndex = 0; taskIndex < TaskCount; taskIndex++)
            {
                tasks[taskIndex] = Task.Run(() =>
                {
                    try
                    {
                        for (int iteration = 0; iteration < IterationsPerTask; iteration++)
                        {
                            results.Enqueue([.. source.Shuffle()]);
                        }
                    }
                    catch (Exception exception)
                    {
                        failures.Enqueue(exception);
                    }
                });
            }

            Task.WaitAll(tasks);

            Assert.That(failures, Is.Empty, string.Join(Environment.NewLine, failures.Select(failure => failure.ToString())));
            Assert.That(results, Has.Count.EqualTo(TaskCount * IterationsPerTask));
            Assert.That(results, Is.All.EquivalentTo(expected));
        }

        [Test]
        public void GivenMultipleThreads_WhenShuffling_ThenTheSourceListIsNeverModified()
        {
            IList<int> source = [4, 8, 16, 32, 42, 48, 64, 96];
            int[] expected = [.. source];
            ConcurrentQueue<Exception> failures = [];

            Task[] tasks = new Task[8];

            for (int taskIndex = 0; taskIndex < tasks.Length; taskIndex++)
            {
                tasks[taskIndex] = Task.Run(() =>
                {
                    try
                    {
                        for (int iteration = 0; iteration < 2_000; iteration++)
                        {
                            source.Shuffle();
                        }
                    }
                    catch (Exception exception)
                    {
                        failures.Enqueue(exception);
                    }
                });
            }

            Task.WaitAll(tasks);

            Assert.That(failures, Is.Empty, string.Join(Environment.NewLine, failures.Select(failure => failure.ToString())));
            Assert.That(source, Is.EqualTo(expected));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        public void GivenAListOfDistinctElements_WhenShuffling_ThenTheResultIsAPermutationOfTheSameLength(int size)
        {
            List<int> source = [.. Enumerable.Range(0, size)];

            IList<int> shuffled = source.Shuffle();

            Assert.That(shuffled, Is.EquivalentTo(source));
            Assert.That(shuffled, Has.Count.EqualTo(size));
        }

        [Test]
        public void GivenAListWithDuplicates_WhenShuffling_ThenTheMultisetIsPreserved()
        {
            List<int> source = [4, 4, 4, 8, 8, 16];

            IList<int> shuffled = source.Shuffle();

            Assert.That(shuffled.Count(value => value == 4), Is.EqualTo(3));
            Assert.That(shuffled.Count(value => value == 8), Is.EqualTo(2));
            Assert.That(shuffled.Count(value => value == 16), Is.EqualTo(1));
        }

        [Test]
        public void GivenAPopulatedList_WhenShuffling_ThenTheListIsNotMutated()
        {
            List<int> source = [4, 8, 16, 32, 42, 48, 64, 96];
            int[] expected = [.. source];

            source.Shuffle();

            Assert.That(source, Is.EqualTo(expected));
        }

        [Test]
        public void GivenAListOfUnicodeStrings_WhenShuffling_ThenTheElementsArePreserved()
        {
            List<string> source = ["café", "naïve", "🦮", "Minecraft"];
            string[] expected = [.. source];

            IList<string> shuffled = source.Shuffle();

            Assert.That(shuffled, Is.EquivalentTo(expected));
        }

        [Test]
        public void GivenASingleElementList_WhenShuffling_ThenANewInstanceContainingThatElementIsReturned()
        {
            IList<string> source = ["Minecraft"];

            IList<string> shuffled = source.Shuffle();

            Assert.That(shuffled, Is.EqualTo(source));
            Assert.That(shuffled, Is.Not.SameAs(source));
        }

        [Test]
        public void GivenAPopulatedList_WhenPoppingRepeatedly_ThenTheElementsAreReturnedInReverseOrder()
        {
            List<string> list = ["Minecraft", "Terraria", "Hades"];

            Assert.That(list.Pop(), Is.EqualTo("Hades"));
            Assert.That(list.Pop(), Is.EqualTo("Terraria"));
            Assert.That(list.Pop(), Is.EqualTo("Minecraft"));
            Assert.That(list, Is.Empty);
            Assert.That(() => list.Pop(), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void GivenAPopulatedList_WhenPopping_ThenTheCountDecreasesByOne()
        {
            List<int> list = [4, 8, 16, 42];
            int initialCount = list.Count;

            list.Pop();

            Assert.That(list, Has.Count.EqualTo(initialCount - 1));
        }

        [Test]
        public void GivenAListContainingNulls_WhenPopping_ThenTheNullIsReturned()
        {
            List<string?> list = ["Minecraft", null];

            Assert.That(list.Pop(), Is.Null);
            Assert.That(list, Is.EqualTo(new[] { "Minecraft" }));
        }

        [Test]
        public void GivenAnArrayBackedList_WhenPopping_ThenANotSupportedExceptionIsThrown()
        {
            int[] array = [4, 8, 16];

            Assert.That(() => array.Pop(), Throws.TypeOf<NotSupportedException>());
        }

        [Test]
        public void GivenAnEmptyList_WhenPopping_ThenTheExceptionNamesNoElements()
        {
            IList<int> collection = [];

            InvalidOperationException? exception = Assert.Throws<InvalidOperationException>(
                () => collection.Pop());

            Assert.That(exception!.Message, Does.Contain("no elements"));
        }
    }
}
