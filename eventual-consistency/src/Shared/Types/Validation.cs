namespace EventualConsistency.Shared.Types
{
    public sealed class Validation<TError, TValue>
    {
        private readonly List<TError> _errors;
        private readonly TValue _value;
        private readonly bool _isValid;

        public static Validation<TError, TValue> Valid(TValue value) => new Validation<TError, TValue>(new List<TError>(), value, true);
        public static Validation<TError, TValue> Invalid(TError error) => new Validation<TError, TValue>(new List<TError> { error }, default!, false);
        public static Validation<TError, TValue> Invalid(List<TError> errors) => new Validation<TError, TValue>(errors, default!, false);
        
        public static implicit operator Validation<TError, TValue>(TValue value) => Validation<TError, TValue>.Valid(value);
        public static implicit operator Validation<TError, TValue>(TError error) => Validation<TError, TValue>.Invalid(error);
        public static implicit operator Validation<TError, TValue>(List<TError> errors) => Validation<TError, TValue>.Invalid(errors);

        public bool IsValid() => _isValid;
        public bool IsInvalid() => !_isValid;

        public void Match(Action<List<TError>> onInvalid, Action<TValue> onValid)
        {
            if (IsValid())
            {
                onValid(_value);
            }
            else
            {
                onInvalid(_errors);
            }
        }

        public Validation<TError, TNewValue> Bind<TNewValue>(Func<TValue, Validation<TError, TNewValue>> binder)
        {
            if (IsInvalid())
            {
                return Validation<TError, TNewValue>.Invalid(_errors);
            }
            return binder(_value);
        }

        public Validation<TError, TNewValue> Map<TNewValue>(Func<TValue, TNewValue> mapper)
        {
            if (IsInvalid())
            {
                return Validation<TError, TNewValue>.Invalid(_errors);
            }
            return Validation<TError, TNewValue>.Valid(mapper(_value));
        }

        private Validation(List<TError> errors, TValue value, bool isValid)
        {
            _errors = errors;
            _value = value;
            _isValid = isValid;
        }
    }
}
