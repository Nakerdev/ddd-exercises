namespace EventualConsistency.AgileProjectManagement.Domain.Projects
{
    public sealed class Project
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


