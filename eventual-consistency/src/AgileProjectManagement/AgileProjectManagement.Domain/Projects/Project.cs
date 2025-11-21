namespace EventualConsistency.AgileProjectManagement.Domain.Projects
{
    public class Project
    {
        public Guid Id { get; private set; }
        public string Name { get; }

        public Project(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
}
}


