using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.AgileProjectManagement.Domain.Projects;
using EventualConsistency.Shared.Types;
using System.Security.Cryptography;

namespace EventualConsistency.AgileProjectManagement.Tests.Unit.Domain.Projects
{
    [TestFixture]
    public class ProjectIdTests
    {
        [Test]
        public void Creates_ProjectId()
        {
            var guidString = "d290f1ee-6c54-4b01-90e6-d701748f0851";

            var projectId = ProjectId.Create(guidString);

            projectId.IsRight().Should().BeTrue();
            Guid.TryParse(guidString, out var guid);
            projectId.Right.Value.Should().Be(guid);
            projectId.Right.ToString().Should().Be(guidString);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void Does_Creates_Project_Id_From_Empty_Valye(string? value)
        {
            var projectId = ProjectId.Create(value);

            projectId.IsLeft().Should().BeTrue();
            projectId.Left.Should().Be(GenericValidationErrorType.Required);
        }

        [Test]
        public void Does_Creates_Project_Id_From_Invalid_Value()
        {
            var projectId = ProjectId.Create("invalid-guid");

            projectId.IsLeft().Should().BeTrue();
            projectId.Left.Should().Be(GenericValidationErrorType.InvalidFormat);
        }

        [Test]
        public void Project_Its_Should_Be_Equals_If_Containt_The_Same_Value()
        {
            var projectId1 = ProjectId.Create("d290f1ee-6c54-4b01-90e6-d701748f0851");
            var projectId2 = ProjectId.Create("d290f1ee-6c54-4b01-90e6-d701748f0851");

            projectId1.Right.Equals(projectId2.Right).Should().BeTrue();
        }

        [Test]
        public void Project_Its_Should_Be_Different_If_Containt_The_Different_Values()
        {
            var projectId1 = ProjectId.Create("d290f1ee-6c54-4b01-90e6-d701748f0851");
            var projectId2 = ProjectId.Create("99dee64f-ed55-4d24-aaa7-af4d1c9c9db8");

            projectId1.Right.Equals(projectId2.Right).Should().BeFalse();
        }
    }
}


