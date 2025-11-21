namespace EventualConsistency.AgileProjectManagement.Domain.Projects
{
    public class Project
    {
        public ProjectId Id { get; private set; }
        public string Name { get; }

        public Project(ProjectId id, string name)
        {
            Id = id;
            Name = name;
        }
}
}


