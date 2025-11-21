using EventualConsistency.AgileProjectManagement.Domain.Projects;
using EventualConsistency.Shared.Types;

namespace EventualConsistency.AgileProjectManagement.Application
{
    public sealed class ProjectCreationCommand
    {
        public ProjectId Id { get; private set; }
        public string Name { get; private set; }
        public bool RequestDiscussion { get; private set; }

        public static Validation<GenericValidationError, ProjectCreationCommand> Create(
            string? id,
            string? name,
            bool requestDiscussion)
        {
            var projectId = ProjectId.Create(id);

            var validationErrors = new List<GenericValidationError>();

            if(string.IsNullOrWhiteSpace(name))
            {
                var error = new GenericValidationError("Name", GenericValidationErrorType.Required);
                validationErrors.Add(error);
            }

            projectId.IfLeft(error => 
            {
                var validationError = new GenericValidationError("Id", error);
                validationErrors.Add(validationError);
            });

            if (validationErrors.Any()) return validationErrors;

            return new ProjectCreationCommand(
                id: projectId.GetOrExeception(), 
                name: name!, 
                requestDiscussion: requestDiscussion);
        }

        private ProjectCreationCommand(ProjectId id, string name, bool requestDiscussion)
        {
            Id = id;
            Name = name;
            RequestDiscussion = requestDiscussion;
        }
    }
}