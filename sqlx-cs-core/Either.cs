using System.Diagnostics.CodeAnalysis;

namespace Sqlx.Core;

/// <summary>
/// Type that is either the left or right type but never both or neither. This is not an extensive
/// implementation of the functional monad but rather a simple implementation for internal purposes.
/// </summary>
/// <typeparam name="TLeft">First possible type</typeparam>
/// <typeparam name="TRight">Second possible type</typeparam>
[SuppressMessage("Performance", "CA1815:Override equals and operator equals on value types")]
public union Either<TLeft, TRight>(TLeft, TRight);
