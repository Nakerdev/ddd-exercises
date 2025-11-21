using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.Shared.Types;

namespace EventualConsistency.Shared.Tests.Unit.Types
{
    [TestFixture]
    public sealed class OptionalTests
    {
        [Test]
        public void Creates_Optional_Type_With_A_Present_Value()
        {
            var optional = Optional<string>.Some("TestValue");

            optional.IsSome().Should().BeTrue();
            optional.IsNone().Should().BeFalse();
            optional.Match(
                onSome: value => value.Should().Be("TestValue"),
                onNone: () => Assert.Fail("Expected a value, but got None."));
        }

        [Test]
        public void Creates_Optional_Implicitly_Type_With_A_Present_Value()
        {
            Optional<string> optional = "TestValue";

            optional.IsSome().Should().BeTrue();
            optional.IsNone().Should().BeFalse();
            optional.Match(
                onSome: value => value.Should().Be("TestValue"),
                onNone: () => Assert.Fail("Expected a value, but got None."));
        }

        [Test]
        public void Creates_Optional_Type_Implicitly_With_A_Present_Value()
        {
            Optional<string> optional = "TestValue";

            optional.IsSome().Should().BeTrue();
            optional.IsNone().Should().BeFalse();
            optional.Match(
                onSome: value => value.Should().Be("TestValue"),
                onNone: () => Assert.Fail("Expected a value, but got None."));
        }

        [Test]
        public void Creates_Optional_Type_Without_A_Value()
        {
            var optional = Optional<string>.None();

            optional.IsSome().Should().BeFalse();
            optional.IsNone().Should().BeTrue();
            optional.Match(
                onSome: value => Assert.Fail("Expected None, but got a value."),
                onNone: () => { /* Test passes as None is expected */ });
        }

        [Test]
        public void Optional_Types_With_Same_Content_Are_Equals()
        {
            var optional1 = Optional<string>.Some("Test");
            var optional2 = Optional<string>.Some("Test");

            optional1.Equals(optional2).Should().BeTrue();
            (optional1 == optional2).Should().BeTrue();
            (optional1 != optional2).Should().BeFalse();
        }

        [Test]
        public void Optional_Types_With_Different_Content_Are_Different()
        {
            var optional1 = Optional<string>.Some("Test");
            var optional2 = Optional<string>.Some("DifferentTest");

            optional1.Equals(optional2).Should().BeFalse();
            (optional1 == optional2).Should().BeFalse();
            (optional1 != optional2).Should().BeTrue();
        }

        [Test]
        public void Optional_Does_Not_Expose_Its_Value_Publicly()
        {
            var valueProperty = typeof(Optional<string>).GetProperty("Value");
            var valueField = typeof(Optional<string>).GetField("_value", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            valueProperty.Should().BeNull("Value should not be exposed as a public property");
            valueField.Should().NotBeNull("_value should exist as a private field");
        }

    }
} 