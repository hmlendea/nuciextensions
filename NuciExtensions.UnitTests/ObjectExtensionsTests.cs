using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

using NUnit.Framework;

using NuciExtensions.UnitTests.Helpers;

namespace NuciExtensions.UnitTests
{
    [TestFixture]
    public sealed class ObjectExtensionsTests
    {
        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        [Test]
        [TestCase(4, 4, false)]
        [TestCase(4, 8, true)]
        [TestCase("Minecraft", "Minecraft", false)]
        [TestCase("Minecraft", "Terraria", true)]
        [TestCase("Minecraft", null, true)]
        [TestCase(null, "Minecraft", true)]
        [TestCase(null, null, false)]
        public void GivenAnObject_WhenCallingNotEquals_ThenTheExpectedValueIsReturned(
            object? object1,
            object? object2,
            bool expected)
            => Assert.That(object1.NotEquals(object2), Is.EqualTo(expected));

        [Test]
        public void GivenAnObject_WhenCallingToJson_ThenTheExpectedValueIsReturned()
        {
            DummyTestObject dummyObject = new()
            {
                StringProperty = "Minecraft",
                IntProperty = 4,
            };

            Assert.That(
                dummyObject.ToJson(),
                Is.EqualTo(
                    $"{{\"{nameof(DummyTestObject.StringProperty)}\":\"Minecraft\"," +
                    $"\"{nameof(DummyTestObject.IntProperty)}\":4}}"));
        }

        [Test]
        [TestCase("{\"StringProperty\":\"test\",\"IntProperty\":123}")]
        [TestCase("{\"StringProperty\":\"\",\"IntProperty\":0}")]
        [TestCase("{\"StringProperty\":\"unicode caf\\u00E9\",\"IntProperty\":-1}")]
        [TestCase("{\"StringProperty\":\"\\uD83C\\uDFAE\",\"IntProperty\":42}")]
        public void GivenAnObject_WhenCallingToJson_ThenTheExpectedValueIsReturned_Parameterised(string expectedJson)
        {
            DummyTestObject? dummyObject = expectedJson.FromJson<DummyTestObject>();
            Assert.That(dummyObject!.ToJson(), Is.EqualTo(expectedJson));
        }

        [Test]
        public void GivenAnObjectAndCustomOptions_WhenCallingToJson_ThenTheConfiguredJsonIsReturned()
        {
            DummyTestObject dummyObject = new()
            {
                StringProperty = "Minecraft",
                IntProperty = 4,
            };

            Assert.That(
                dummyObject.ToJson(jsonOptions),
                Is.EqualTo("{\"stringProperty\":\"Minecraft\",\"intProperty\":4}"));
        }

        [Test]
        public void GivenANullObject_WhenCallingToJson_ThenTheJsonNullLiteralIsReturned()
        {
            DummyTestObject? dummyObject = null;

            Assert.That(dummyObject!.ToJson(), Is.EqualTo("null"));
        }

        [Test]
        public void GivenANullObjectAndCustomOptions_WhenCallingToJson_ThenTheJsonNullLiteralIsReturned()
        {
            DummyTestObject? dummyObject = null;

            Assert.That(dummyObject!.ToJson(jsonOptions), Is.EqualTo("null"));
        }

        [Test]
        [TestCase((short)4, 4, true)]
        [TestCase(4, 4, false)]
        public void GivenTwoBoxedValues_WhenCallingNotEquals_ThenTheBoxedEqualityIsUsed(
            object? first, object? second, bool expected)
            => Assert.That(first.NotEquals(second), Is.EqualTo(expected));

        [Test]
        public void GivenTwoBoxedValuesOfDifferentTypes_WhenCallingNotEquals_ThenTrueIsReturned()
            => Assert.That(((object)4).NotEquals((object)4.0), Is.True);

        [Test]
        public void GivenTwoStructurallyEqualObjects_WhenCallingNotEquals_ThenFalseIsReturned()
        {
            DummyTestObject first = new() { StringProperty = "Minecraft", IntProperty = 4 };
            DummyTestObject second = new() { StringProperty = "Minecraft", IntProperty = 4 };

            Assert.That(first.NotEquals(second), Is.False);
        }

        [Test]
        public void GivenTwoStructurallyDifferentObjects_WhenCallingNotEquals_ThenTrueIsReturned()
        {
            DummyTestObject first = new() { StringProperty = "Minecraft", IntProperty = 4 };
            DummyTestObject second = new() { StringProperty = "Terraria", IntProperty = 4 };

            Assert.That(first.NotEquals(second), Is.True);
        }

        [Test]
        public void GivenTheSameReference_WhenCallingNotEquals_ThenFalseIsReturned()
        {
            DummyTestObject reference = new() { StringProperty = "Minecraft", IntProperty = 4 };

            Assert.That(reference.NotEquals(reference), Is.False);
        }

        [Test]
        public void GivenAValueAndANull_WhenCallingNotEquals_ThenTrueIsReturned()
            => Assert.That(((object)4).NotEquals((object?)null), Is.True);

        [Test]
        [TestCase(613)]
        [TestCase(int.MinValue)]
        [TestCase(int.MaxValue)]
        public void GivenAnInteger_WhenConvertingToJson_ThenTheLiteralIsReturned(int value)
            => Assert.That(value.ToJson(), Is.EqualTo(value.ToString(System.Globalization.CultureInfo.InvariantCulture)));

        [Test]
        public void GivenAString_WhenConvertingToJson_ThenTheQuotedLiteralIsReturned()
            => Assert.That("Minecraft".ToJson(), Is.EqualTo("\"Minecraft\""));

        [Test]
        public void GivenAnIntegerArray_WhenConvertingToJson_ThenTheArrayLiteralIsReturned()
            => Assert.That(new[] { 4, 8, 16 }.ToJson(), Is.EqualTo("[4,8,16]"));

        [Test]
        public void GivenAnIntegerArrayAndCustomOptions_WhenConvertingToJson_ThenTheArrayLiteralIsReturned()
            => Assert.That(new[] { 4, 8, 16 }.ToJson(jsonOptions), Is.EqualTo("[4,8,16]"));

        [Test]
        public void GivenAnObjectWithAnIgnoredNullProperty_WhenConvertingToJson_ThenTheNullPropertyIsOmitted()
        {
            JsonSerializerOptions options = new()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            };

            DummyNullableTestObject value = new() { Name = "Minecraft", Description = null };

            Assert.That(value.ToJson(options), Is.EqualTo("{\"Name\":\"Minecraft\"}"));
        }

        [Test]
        public void GivenAJsonStringWithASurrogatePair_WhenDeserialising_ThenTheEmojiIsPreserved()
        {
            string json = "{\"StringProperty\":\"🦮\",\"IntProperty\":4}";

            DummyTestObject? value = json.FromJson<DummyTestObject>();

            Assert.That(value!.StringProperty, Is.EqualTo("🦮"));
        }

        [Test]
        public void GivenAJsonNumber_WhenDeserialising_ThenTheNumberIsReturned()
            => Assert.That("42".FromJson<int>(), Is.EqualTo(42));

        [Test]
        public void GivenAJsonArray_WhenDeserialising_ThenTheArrayIsReturned()
            => Assert.That("[4,8,16]".FromJson<int[]>(), Is.EqualTo(new[] { 4, 8, 16 }));

        [Test]
        public void GivenAWhitespacePaddedJsonString_WhenDeserialising_ThenTheObjectIsReturned()
        {
            DummyTestObject? value = "  {\"StringProperty\":\"Minecraft\",\"IntProperty\":4}  "
                .FromJson<DummyTestObject>();

            Assert.That(value, Is.EqualTo(new DummyTestObject { StringProperty = "Minecraft", IntProperty = 4 }));
        }

        [Test]
        public void GivenAJsonStringWithUnknownProperties_WhenDeserialising_ThenTheKnownPropertiesArePopulated()
        {
            DummyTestObject? value = "{\"StringProperty\":\"Minecraft\",\"IntProperty\":4,\"Unexpected\":true}"
                .FromJson<DummyTestObject>();

            Assert.That(value, Is.EqualTo(new DummyTestObject { StringProperty = "Minecraft", IntProperty = 4 }));
        }

        [Test]
        public void GivenACamelCaseJsonStringAndCamelCaseOptions_WhenDeserialising_ThenTheObjectIsReturned()
        {
            JsonSerializerOptions options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            DummyTestObject? value = "{\"stringProperty\":\"Minecraft\",\"intProperty\":4}"
                .FromJson<DummyTestObject>(options);

            Assert.That(value, Is.EqualTo(new DummyTestObject { StringProperty = "Minecraft", IntProperty = 4 }));
        }

        [Test]
        [TestCase("{\"IntProperty\":\"not-a-number\"}")]
        [TestCase("{\"StringProperty\":123456}")]
        [TestCase("{")]
        [TestCase("")]
        public void GivenAJsonStringIncompatibleWithTheTargetType_WhenDeserialising_ThenAJsonExceptionIsThrown(string json)
            => Assert.That(() => json.FromJson<DummyTestObject>(), Throws.TypeOf<JsonException>());

        [Test]
        public void GivenAJsonStringOnMultipleThreads_WhenDeserialising_ThenNoFailureOccursAndTheResultsAgree()
        {
            const string Json = "{\"StringProperty\":\"Minecraft\",\"IntProperty\":4}";
            DummyTestObject expected = new() { StringProperty = "Minecraft", IntProperty = 4 };

            Task<DummyTestObject?>[] tasks = [.. Enumerable
                .Range(0, 16)
                .Select(_ => Task.Run(() => Json.FromJson<DummyTestObject>()))];

            Task.WaitAll(tasks);

            Assert.That(tasks, Has.All.Matches<Task<DummyTestObject?>>(task => expected.Equals(task.Result)));
        }
    }
}
