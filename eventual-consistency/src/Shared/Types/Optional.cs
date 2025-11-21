namespace EventualConsistency.Shared.Types
{
    public class Optional<T>
    {
        private readonly T _value;
        private readonly bool _hasValue;
        public T Value
        {
            get
            {
                if (!_hasValue) throw new InvalidOperationException("No value present");
                return _value;
            }
        }
        

        public static Optional<T> Some(T value) => new Optional<T>(value, true);
        public static Optional<T> None() => new Optional<T>(default!, false);

        public static implicit operator Optional<T>(T value) => Optional<T>.Some(value);

        public bool IsSome() => _hasValue;
        public bool IsNone() => !_hasValue;

        public void Match(Action<T> onSome, Action onNone)
        {
            if (IsSome())
            {
                onSome(_value);
            }
            else
            {
                onNone();
            }
        }

        private Optional(T value, bool hasValue)
        {
            _value = value;
            _hasValue = hasValue;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Optional<T> other) return false;
            if (_hasValue != other._hasValue) return false;
            if (IsNone() && other.IsNone()) return true;

            return EqualityComparer<T>.Default.Equals(_value, other._value);
        }

        public override int GetHashCode()
        {
            if (IsNone()) return 0;
            return _value?.GetHashCode() ?? 0;
        }

        public static bool operator ==(Optional<T> left, Optional<T> right)
        {
            if (left is null && right is null) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Optional<T> left, Optional<T> right)
        {
            return !(left == right);
        }
    }
}
