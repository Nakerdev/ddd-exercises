using EventualConsistency.AgileProjectManagement.Domain.Projects;
using EventualConsistency.Shared.Types;

namespace EventualConsistency.AgileProjectManagement.Application
{
    public class ProjectCreationRequest
    {
        public ProjectId Id {get; private set;}
        public string Name {get; private set;}

        public static Validation<GenericValidationError, ProjectCreationRequest> Create(
            string? id,
            string? name)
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

            return new ProjectCreationRequest(projectId.GetOrExeception(), name);
        }

        private ProjectCreationRequest(ProjectId id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}