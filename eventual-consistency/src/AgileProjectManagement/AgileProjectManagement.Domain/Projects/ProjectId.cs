using EventualConsistency.Shared.Types;

namespace EventualConsistency.AgileProjectManagement.Domain.Projects
{
    public sealed class ProjectId
    {
        public Guid Value { get; private set; }

        public static Either<GenericValidationErrorType, ProjectId> Create(string? value)
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                return GenericValidationErrorType.Required;
            }
            if (!Guid.TryParse(value, out var guid))
            {
                return GenericValidationErrorType.InvalidFormat;
            }

            return new ProjectId(guid);
        }

        private ProjectId(Guid value)
        {
            Value = value;
        }

        public override string ToString()
        {
            return Value.ToString("D");
        }

        public override bool Equals(object? obj)
        {
            if (obj is not ProjectId other) return false;
            return Value.Equals(other.Value);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
    }
}


