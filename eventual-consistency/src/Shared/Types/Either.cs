namespace EventualConsistency.Shared.Types
{
    public sealed class Either<TLeft, TRight>
    {
        private readonly TLeft _left;
        private readonly TRight _right;
        private readonly bool _isRight;

        public static Either<TLeft, TRight> OfLeft(TLeft value) => new Either<TLeft, TRight>(value, default!, false);
        public static Either<TLeft, TRight> OfRight(TRight value) => new Either<TLeft, TRight>(default!, value, true);
        public static implicit operator Either<TLeft, TRight>(TRight right) => Either<TLeft, TRight>.OfRight(right);
        public static implicit operator Either<TLeft, TRight>(TLeft left) => Either<TLeft, TRight>.OfLeft(left);

        public bool IsRight() => _isRight;
        public bool IsLeft() => !_isRight;

        public void Match(Action<TLeft> onLeft, Action<TRight> onRight)
        {
            if (IsRight())
            {
                onRight(_right);
            }
            else
            {
                onLeft(_left);
            }
        }

        public void IfLeft(Action<TLeft> onLeft)
        {
            if (IsLeft())
            {
                onLeft(_left);
            }
        }

        public TRight GetOrExeception()
        {
            if (IsRight())
            {
                return _right;
            }
            throw new InvalidOperationException("Either does not contain a Right value.");
        }

        public Either<TLeft, TNewRight> Bind<TNewRight>(Func<TRight, Either<TLeft, TNewRight>> binder)
        {
            if (IsLeft())
            {
                return Either<TLeft, TNewRight>.OfLeft(_left);
            }
            return binder(_right);
        }

        public Either<TLeft, TNewRight> Map<TNewRight>(Func<TRight, TNewRight> mapper)
        {
            if (IsLeft())
            {
                return Either<TLeft, TNewRight>.OfLeft(_left);
            }
            return Either<TLeft, TNewRight>.OfRight(mapper(_right));
        }

        private Either(TLeft left, TRight right, bool isRight)
        {
            _left = left;
            _right = right;
            _isRight = isRight;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Either<TLeft, TRight> other) return false;
            if (_isRight != other._isRight) return false;

            if (IsRight())
            {
                return EqualityComparer<TRight>.Default.Equals(_right, other._right);
            }
            else
            {
                return EqualityComparer<TLeft>.Default.Equals(_left, other._left);
            }
        }

        public override int GetHashCode()
        {
            if (IsRight())
            {
                return _right?.GetHashCode() ?? 0;
            }
            else
            {
                return _left?.GetHashCode() ?? 0;
            }
        }

        public static bool operator ==(Either<TLeft, TRight> first, Either<TLeft, TRight> second)
        {
            if (first is null && second is null) return true;
            if (first is null || second is null) return false;
            return first.Equals(second);
        }

        public static bool operator !=(Either<TLeft, TRight> first, Either<TLeft, TRight> second)
        {
            return !(first == second);
        }
    }
}
