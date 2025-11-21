using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.AgileProjectManagement.Domain.Projects;
using EventualConsistency.Shared.Types;

namespace EventualConsistency.AgileProjectManagement.Tests.Unit.Domain.Projects
{
    [TestFixture]
    public sealed class ProjectIdTests
    {
        [Test]
        public void Creates_ProjectId()
        {
            var guidString = "d290f1ee-6c54-4b01-90e6-d701748f0851";

            var projectId = ProjectId.Create(guidString);

            projectId.IsRight().Should().BeTrue();
            projectId.Match(
                onLeft: _ => Assert.Fail("Expected a ProjectId, but got an error."),
                onRight: id => 
                {
                    Guid.TryParse(guidString, out var guid);
                    id.Value.Should().Be(guid);
                    id.Value.ToString().Should().Be(guidString);
                });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void Does_Creates_Project_Id_From_Empty_Valye(string? value)
        {
            var projectId = ProjectId.Create(value);

            projectId.IsLeft().Should().BeTrue();
            projectId.Match(
                onRight: _ => Assert.Fail("Expected a validation error, but got a ProjectId."),
                onLeft: error => 
                {
                    error.Should().Be(GenericValidationErrorType.Required);
                });
        }

        [Test]
        public void Does_Creates_Project_Id_From_Invalid_Value()
        {
            var projectId = ProjectId.Create("invalid-guid");

            projectId.IsLeft().Should().BeTrue();
            projectId.Match(
                onRight: _ => Assert.Fail("Expected a validation error, but got a ProjectId."),
                onLeft: error => 
                {
                    error.Should().Be(GenericValidationErrorType.InvalidFormat);
                });
        }

        [Test]
        public void Project_Its_Should_Be_Equals_If_Containt_The_Same_Value()
        {
            var projectId1 = ProjectId.Create("d290f1ee-6c54-4b01-90e6-d701748f0851");
            var projectId2 = ProjectId.Create("d290f1ee-6c54-4b01-90e6-d701748f0851");

            var result = projectId1.Bind(id1 =>
                projectId2.Map(id2 => id1.Equals(id2)));

            result.Match(
                onLeft: _ => Assert.Fail("Expected ProjectIds, but got errors."),
                onRight: areEqual => areEqual.Should().BeTrue());
        }

        [Test]
        public void Project_Its_Should_Be_Different_If_Containt_The_Different_Values()
        {
            var projectId1 = ProjectId.Create("d290f1ee-6c54-4b01-90e6-d701748f0851");
            var projectId2 = ProjectId.Create("99dee64f-ed55-4d24-aaa7-af4d1c9c9db8");

            var result = projectId1.Bind(id1 =>
                projectId2.Map(id2 => id1.Equals(id2)));

            result.Match(
                onLeft: _ => Assert.Fail("Expected ProjectIds, but got errors."),
                onRight: areEqual => areEqual.Should().BeFalse());
        }
    }
}


