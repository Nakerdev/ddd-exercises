using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.Shared.Types;

namespace EventualConsistency.Shared.Tests.Unit.Test
{
    [TestFixture]
    public class EitherTests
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
        public void Prevents_Access_To_Right_Value_When_It_Is_Left()
        {
            var either = Either<string, int>.OfLeft("Error");
            Assert.Throws<InvalidOperationException>(() =>
            {
                var value = either.Right;
            });
        }

        [Test]
        public void Prevents_Access_To_Left_Value_When_It_Is_Right()
        {
            var either = Either<string, int>.OfRight(42);
            Assert.Throws<InvalidOperationException>(() =>
            {
                var value = either.Left;
            });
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
    }
}
