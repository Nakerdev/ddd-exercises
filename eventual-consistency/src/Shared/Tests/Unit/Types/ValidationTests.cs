using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.Shared.Types;

namespace EventualConsistency.Shared.Tests.Unit.Test
{
    [TestFixture]
    public class ValidationTests
    {
        [Test]
        public void Creates_Validation_Type_With_Valid_Value()
        {
            var validation = Validation<string, int>.Valid(42);

            validation.IsValid().Should().BeTrue();
            validation.IsInvalid().Should().BeFalse();
            validation.Match(
                onInvalid: errors => Assert.Fail("Expected a Valid value, but got Invalid."),
                onValid: value => value.Should().Be(42));
        }

        [Test]
        public void Creates_Validation_Type_With_Errors()
        {
            var validation = Validation<string, int>.Invalid(new List<string> { "Error1", "Error2", "Error3" });

            validation.IsInvalid().Should().BeTrue();
            validation.IsValid().Should().BeFalse();
            validation.Match(
                onInvalid: errors => 
                {
                    errors.Should().HaveCount(3);
                    errors.Should().Contain("Error1");
                    errors.Should().Contain("Error2");
                    errors.Should().Contain("Error3");
                },
                onValid: value => Assert.Fail("Expected Invalid, but got a Valid value."));
        }

        [Test]
        public void Combines_Two_Valid_Validations()
        {
            var validation1 = Validation<string, int>.Valid(42);
            var validation2 = Validation<string, int>.Valid(99);

            var result = validation1.Combine(validation2);

            result.IsValid().Should().BeTrue();
            result.Match(
                onInvalid: errors => Assert.Fail("Expected Valid, but got Invalid."),
                onValid: value => value.Should().Be(42));
        }

        [Test]
        public void Combines_Valid_And_Invalid_Validations()
        {
            var validation1 = Validation<string, int>.Valid(42);
            var validation2 = Validation<string, int>.Invalid(new List<string> { "Error1" });

            var result = validation1.Combine(validation2);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors => 
                {
                    errors.Should().HaveCount(1);
                    errors[0].Should().Be("Error1");
                },
                onValid: value => Assert.Fail("Expected Invalid, but got Valid."));
        }

        [Test]
        public void Combines_Two_Invalid_Validations_Accumulates_All_Errors()
        {
            var validation1 = Validation<string, int>.Invalid(new List<string> { "Error1", "Error2" });
            var validation2 = Validation<string, int>.Invalid(new List<string> { "Error3" });

            var result = validation1.Combine(validation2);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors => 
                {
                    errors.Should().HaveCount(3);
                    errors.Should().Contain("Error1");
                    errors.Should().Contain("Error2");
                    errors.Should().Contain("Error3");
                },
                onValid: value => Assert.Fail("Expected Invalid, but got Valid."));
        }

        [Test]
        public void Map_Transforms_Valid_Value()
        {
            var validation = Validation<string, int>.Valid(42);

            var result = validation.Map(x => x * 2);

            result.IsValid().Should().BeTrue();
            result.Match(
                onInvalid: errors => Assert.Fail("Expected Valid, but got Invalid."),
                onValid: value => value.Should().Be(84));
        }

        [Test]
        public void Map_Preserves_Errors_When_Invalid()
        {
            var validation = Validation<string, int>.Invalid(new List<string> { "Error1" });

            var result = validation.Map(x => x * 2);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors => 
                {
                    errors.Should().HaveCount(1);
                    errors[0].Should().Be("Error1");
                },
                onValid: value => Assert.Fail("Expected Invalid, but got Valid."));
        }

        [Test]
        public void Bind_Chains_Valid_Validations()
        {
            var validation = Validation<string, int>.Valid(42);

            var result = validation.Bind(x => Validation<string, string>.Valid(x.ToString()));

            result.IsValid().Should().BeTrue();
            result.Match(
                onInvalid: errors => Assert.Fail("Expected Valid, but got Invalid."),
                onValid: value => value.Should().Be("42"));
        }

        [Test]
        public void Bind_Preserves_Errors_When_Invalid()
        {
            var validation = Validation<string, int>.Invalid(new List<string> { "Error1" });

            var result = validation.Bind(x => Validation<string, string>.Valid(x.ToString()));

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors => 
                {
                    errors.Should().HaveCount(1);
                    errors[0].Should().Be("Error1");
                },
                onValid: value => Assert.Fail("Expected Invalid, but got Valid."));
        }

        [Test]
        public void Validation_Does_Not_Expose_Errors_Property_Publicly()
        {
            var errorsProperty = typeof(Validation<string, int>).GetProperty("Errors");
            var errorsField = typeof(Validation<string, int>).GetField("_errors", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            errorsProperty.Should().BeNull("Errors should not be exposed as a public property");
            errorsField.Should().NotBeNull("_errors should exist as a private field");
        }

        [Test]
        public void Validation_Does_Not_Expose_Value_Property_Publicly()
        {
            var valueProperty = typeof(Validation<string, int>).GetProperty("Value");
            var valueField = typeof(Validation<string, int>).GetField("_value", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            valueProperty.Should().BeNull("Value should not be exposed as a public property");
            valueField.Should().NotBeNull("_value should exist as a private field");
        }
    }
}
