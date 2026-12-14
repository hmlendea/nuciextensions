using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

using FluentAssertions;

using NUnit.Framework;

using NuciExtensions.IntegrationTests.Helpers;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios that combine the object and string JSON extensions with the collection
    /// extensions, so serialised, transformed and re-hydrated data keeps its integrity.
    /// </summary>
    [TestFixture]
    public sealed class SerialisationIntegrationTests
    {
        private static readonly JsonSerializerOptions CamelCaseOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
        };

        private static readonly string[] GameCollection =
        [
            "Dark Souls III",
            "Minecraft",
            "Terraria",
            "Among Us",
        ];

        [Test]
        public void GivenADomainObject_WhenSerialisingAndDeserialising_ThenTheObjectRoundTripsUnchanged()
        {
            DummyTestObject original = new()
            {
                StringProperty = "Solaire of Astora",
                IntProperty = 613,
            };

            string json = original.ToJson(CamelCaseOptions);
            DummyTestObject? restored = json.FromJson<DummyTestObject>(CamelCaseOptions);

            json.Should().Be("{\"stringProperty\":\"Solaire of Astora\",\"intProperty\":613}");
            restored.Should().Be(original);
        }

        [Test]
        public void GivenACollectionOfObjects_WhenSerialisingAndDeserialisingTheCollection_ThenEveryElementSurvives()
        {
            List<DummyTestObject> original =
            [
                new DummyTestObject { StringProperty = "Minecraft", IntProperty = 4 },
                new DummyTestObject { StringProperty = "Terraria", IntProperty = 8 },
                new DummyTestObject { StringProperty = "Among Us", IntProperty = 16 },
            ];

            string json = original.ToJson();
            List<DummyTestObject>? restored = json.FromJson<List<DummyTestObject>>();

            restored.Should().Equal(original);
        }

        [Test]
        public void GivenADictionary_WhenSerialisingAndDeserialising_ThenEveryEntrySurvives()
        {
            Dictionary<string, int> original = new()
            {
                { "Minecraft", 4 },
                { "Terraria", 8 },
                { "Dark Souls III", 16 },
            };

            string json = original.ToJson();
            Dictionary<string, int>? restored = json.FromJson<Dictionary<string, int>>();

            restored.Should().Equal(original);
        }

        [Test]
        public void GivenADictionary_WhenAddingOrUpdatingAndLookingUp_ThenTheLatestValueIsReturned()
        {
            Dictionary<string, string> dictionary = [];

            dictionary.AddOrUpdate("Minecraft", "Dark Souls III");
            dictionary.AddOrUpdate("Terraria", "Among Us");
            dictionary.AddOrUpdate("Minecraft", "Terraria");

            dictionary.TryGetValue("Minecraft").Should().Be("Terraria");
            dictionary.TryGetValue("missing").Should().BeNull();
        }

        [Test]
        public void GivenACollectionWithRepeatedElements_WhenSerialisingAndFindingDuplicates_ThenTheDistinctDuplicatesAreProduced()
        {
            string[] original = ["Minecraft", "Terraria", "Minecraft", "Among Us", "Terraria", "Terraria"];

            string json = original.ToJson();
            string[]? restored = json.FromJson<string[]>();

            restored.Should().NotBeNull();
            restored!.GetDuplicates().Should().BeEquivalentTo(["Minecraft", "Terraria"]);
        }

        [Test]
        public void GivenASerialisedCollection_WhenDeserialisingAndSelectingARandomElement_ThenAnElementOfTheCollectionIsReturned()
        {
            string json = GameCollection.ToJson();
            string[]? restored = json.FromJson<string[]>();

            restored.Should().NotBeNull();

            string selectedElement = restored!.GetRandomElement(new Random(613));

            GameCollection.Should().Contain(selectedElement);
        }

        [Test]
        public void GivenASerialisedList_WhenDeserialisingShufflingAndPopping_ThenTheCollectionIsPreservedWithoutThePoppedElement()
        {
            string json = GameCollection.ToJson();
            List<string>? restored = json.FromJson<List<string>>();

            restored.Should().NotBeNull();

            IList<string> shuffled = restored!.Shuffle();
            string popped = shuffled.Pop();

            shuffled.Should().HaveCount(GameCollection.Length - 1);
            shuffled.Should().NotContain(popped);
            shuffled.Concat([popped]).Should().BeEquivalentTo(GameCollection);
        }

        [Test]
        public void GivenInvalidJson_WhenDeserialisingIntoADomainObject_ThenAJsonExceptionIsThrown()
        {
            Action act = () => "{ not really json }".FromJson<DummyTestObject>();

            act.Should().Throw<JsonException>();
        }

        [Test]
        public void GivenANullReference_WhenSerialising_ThenTheJsonNullLiteralIsProduced()
        {
            DummyTestObject? subject = null;

            subject.ToJson().Should().Be("null");
        }
    }
}
