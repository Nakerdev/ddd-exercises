using EventualConsistency.AgileProjectManagement.Domain.Projects;

namespace EventualConsistency.AgileProjectManagement.Application
{
    public class ProjectCreationRequest
    {
        public ProjectId Id {get; private set;}
        public string Name {get; private set;}

        private ProjectCreationRequest(ProjectId id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}