using NUnit.Framework;
using FluentAssertions;

using EventualConsistency.AgileProjectManagement.Application;
using EventualConsistency.Shared.Types;

namespace EventualConsistency.AgileProjectManagement.Tests.Unit.Application
{
    [TestFixture]
    public class ProjectCreationRequestTests
    {
        [Test]
        public void Creates_Request()
        {
            var id = "d290f1ee-6c54-4b01-90e6-d701748f0851";
            var name = "My Project";

            var result = ProjectCreationRequest.Create(id, name);

            result.IsValid().Should().BeTrue();
            result.Match(
                onInvalid: errors => Assert.Fail("Expected a valid ProjectCreationRequest, but got validation errors."),
                onValid: request =>
                {
                    request.Id.Value.ToString().Should().Be(id);
                    request.Name.Should().Be(name);
                });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Does_Not_Create_Request_With_Empty_Name(string? name)
        {
            var id = "d290f1ee-6c54-4b01-90e6-d701748f0851";

            var result = ProjectCreationRequest.Create(id, name);

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors =>
                {
                    errors.Should().HaveCount(1);
                    errors[0].Id.Should().Be("Name");
                    errors[0].Type.Should().Be(GenericValidationErrorType.Required);
                },
                onValid: request => Assert.Fail("Expected validation errors, but got a valid ProjectCreationRequest."));
        }

        public void Does_Not_Create_Request_When_Project_Does_Not_Comply_Business_Rules()
        {
            var result = ProjectCreationRequest.Create(id: "invalid-id", name: "My Project");

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors =>
                {
                    errors.Should().HaveCount(1);
                    errors[0].Id.Should().Be("Id");
                },
                onValid: request => Assert.Fail("Expected validation errors, but got a valid ProjectCreationRequest."));
        }

        [Test]
        public void Accumulates_Validation_Errors()
        {
            var result = ProjectCreationRequest.Create(id: "invalid-guid", name: "");

            result.IsInvalid().Should().BeTrue();
            result.Match(
                onInvalid: errors =>
                {
                    errors.Should().HaveCount(2);
                    errors.Should().Contain(e => e.Id == "Name" && e.Type == GenericValidationErrorType.Required);
                    errors.Should().Contain(e => e.Id == "Id" && e.Type == GenericValidationErrorType.InvalidFormat);
                },
                onValid: request => Assert.Fail("Expected validation errors, but got a valid ProjectCreationRequest."));
        }
    }
}




