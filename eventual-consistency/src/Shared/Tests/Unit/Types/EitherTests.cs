using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.Shared.Types;

namespace EventualConsistency.Shared.Tests.Unit.Test
{
    [TestFixture]
    public sealed class EitherTests
    {
        [Test]
        public void Creates_Either_Type_With_A_Left_Value()
        {
            var either = Either<string, int>.OfLeft("Error");

            either.IsLeft().Should().BeTrue();
            either.IsRight().Should().BeFalse();
            either.Match(
                onLeft: value => value.Should().Be("Error"),
                onRight: value => Assert.Fail("Expected a Left value, but got Right."));
        }

        [Test]
        public void Creates_Either_Implicitly_Type_With_A_Left_Value()
        {
            Either<string, int> either = "Error";

            either.IsLeft().Should().BeTrue();
            either.IsRight().Should().BeFalse();
            either.Match(
                onLeft: value => value.Should().Be("Error"),
                onRight: value => Assert.Fail("Expected a Left value, but got Right."));
        }

        [Test]
        public void Creates_Either_Type_With_A_Right_Value()
        {
            var either = Either<string, int>.OfRight(42);

            either.IsRight().Should().BeTrue();
            either.IsLeft().Should().BeFalse();
            either.Match(
                onLeft: value => Assert.Fail("Expected a Right value, but got Left."),
                onRight: value => value.Should().Be(42));
        }

        [Test]
        public void Creates_Either_Implicitly_Type_With_A_Right_Value()
        {
            Either<string, int> either = 42;

            either.IsRight().Should().BeTrue();
            either.IsLeft().Should().BeFalse();
            either.Match(
                onLeft: value => Assert.Fail("Expected a Right value, but got Left."),
                onRight: value => value.Should().Be(42));
        }

        [Test]
        public void Either_Types_With_Same_Left_Content_Are_Equals()
        {
            var either1 = Either<string, int>.OfLeft("Error");
            var either2 = Either<string, int>.OfLeft("Error");

            either1.Equals(either2).Should().BeTrue();
            (either1 == either2).Should().BeTrue();
            (either1 != either2).Should().BeFalse();
        }

        [Test]
        public void Either_Types_With_Same_Right_Content_Are_Equals()
        {
            var either1 = Either<string, int>.OfRight(42);
            var either2 = Either<string, int>.OfRight(42);

            either1.Equals(either2).Should().BeTrue();
            (either1 == either2).Should().BeTrue();
            (either1 != either2).Should().BeFalse();
        }

        [Test]
        public void Either_Types_With_Different_Left_Content_Are_Different()
        {
            var either1 = Either<string, int>.OfLeft("Error1");
            var either2 = Either<string, int>.OfLeft("Error2");

            either1.Equals(either2).Should().BeFalse();
            (either1 == either2).Should().BeFalse();
            (either1 != either2).Should().BeTrue();
        }

        [Test]
        public void Either_Types_With_Different_Right_Content_Are_Different()
        {
            var either1 = Either<string, int>.OfRight(42);
            var either2 = Either<string, int>.OfRight(99);

            either1.Equals(either2).Should().BeFalse();
            (either1 == either2).Should().BeFalse();
            (either1 != either2).Should().BeTrue();
        }

        [Test]
        public void Either_Types_With_Left_And_Right_Are_Different()
        {
            var either1 = Either<string, int>.OfLeft("Error");
            var either2 = Either<string, int>.OfRight(42);

            either1.Equals(either2).Should().BeFalse();
            (either1 == either2).Should().BeFalse();
            (either1 != either2).Should().BeTrue();
        }

        [Test]
        public void Gets_Right_Value()
        {
            Either<string, int> either = 12;
            var rightValue = either.GetOrExeception();
            rightValue.Should().Be(12);
        }

        [Test]
        public void Getting_Right_Value_From_Left_Throws_Exception()
        {
            Either<string, int> either = "Error";

            Action act = () => either.GetOrExeception();

            act.Should().Throw<InvalidOperationException>();
        }

        [Test]
        public void Either_Does_Not_Expose_Left_Property_Publicly()
        {
            var leftProperty = typeof(Either<string, int>).GetProperty("Left");
            var leftField = typeof(Either<string, int>).GetField("_left", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            leftProperty.Should().BeNull("Left should not be exposed as a public property");
            leftField.Should().NotBeNull("_left should exist as a private field");
        }

        [Test]
        public void Either_Does_Not_Expose_Right_Property_Publicly()
        {
            var rightProperty = typeof(Either<string, int>).GetProperty("Right");
            var rightField = typeof(Either<string, int>).GetField("_right", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            rightProperty.Should().BeNull("Right should not be exposed as a public property");
            rightField.Should().NotBeNull("_right should exist as a private field");
        }
    }
}
