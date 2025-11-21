namespace EventualConsistency.Shared.Types
{
    public sealed class GenericValidationError
    {
        public string Id { get; private set; }
        public GenericValidationErrorType Type { get; private set; }

        public GenericValidationError(string id, GenericValidationErrorType type)
        {
            Id = id;
            Type = type;
        }
    }
}
