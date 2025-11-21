using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.AgileProjectManagement.Application;
using EventualConsistency.Shared.Types;

namespace EventualConsistency.AgileProjectManagement.Tests.Unit.Application
{
    [TestFixture]
    public sealed class ProjectCreationCommandTests
    {
        [Test]
        public void Creates_Command()
        {
            var id = "d290f1ee-6c54-4b01-90e6-d701748f0851";
            var name = "My Project";
            var requestDiscussion = true;

            var result = ProjectCreationCommand.Create(id, name, requestDiscussion);

            result.IsValid().Should().BeTrue();
            result.Match(
                onInvalid: errors => Assert.Fail("Expected a valid ProjectCreationCommand, but got validation errors."),
                onValid: request =>
                {
                    request.Id.Value.ToString().Should().Be(id);
                    request.Name.Should().Be(name);
                    request.RequestDiscussion.Should().Be(requestDiscussion);
                });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Does_Not_Create_Command_With_Empty_Name(string? name)
        {
            var id = "d290f1ee-6c54-4b01-90e6-d701748f0851";

            var result = ProjectCreationCommand.Create(id, name, requestDiscussion: false);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors =>
                {
                    errors.Should().HaveCount(1);
                    errors[0].Id.Should().Be("Name");
                    errors[0].Type.Should().Be(GenericValidationErrorType.Required);
                },
                onValid: request => Assert.Fail("Expected validation errors, but got a valid ProjectCreationCommand."));
        }

        public void Does_Not_Create_Command_When_Project_Does_Not_Comply_Business_Rules()
        {
            var result = ProjectCreationCommand.Create(id: "invalid-id", name: "My Project", requestDiscussion: false);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors =>
                {
                    errors.Should().HaveCount(1);
                    errors[0].Id.Should().Be("Id");
                },
                onValid: request => Assert.Fail("Expected validation errors, but got a valid ProjectCreationCommand."));
        }

        [Test]
        public void Accumulates_Validation_Errors()
        {
            var result = ProjectCreationCommand.Create(id: "invalid-guid", name: "", requestDiscussion: false);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors =>
                {
                    errors.Should().HaveCount(2);
                    errors.Should().Contain(e => e.Id == "Name" && e.Type == GenericValidationErrorType.Required);
                    errors.Should().Contain(e => e.Id == "Id" && e.Type == GenericValidationErrorType.InvalidFormat);
                },
                onValid: request => Assert.Fail("Expected validation errors, but got a valid ProjectCreationCommand."));
        }
    }
}




