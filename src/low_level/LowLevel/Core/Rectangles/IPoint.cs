namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a contract for points.
	/// </summary>
	/// <typeparam name="TSelf">The type of the point itself.</typeparam>
	/// <typeparam name="TNumber">The type of the values that the point is made out of.</typeparam>
	public interface IPoint<TSelf, out TNumber> :
#if NET7_0_OR_GREATER
		IEqualityOperators<TSelf, TSelf, bool>,
#endif
		IEquatable<TSelf>
		where TSelf : unmanaged, IEqualityOperators<TSelf, TSelf, bool>
		where TNumber : unmanaged, INumber<TNumber>
	{
		#region Properties
		/// <summary>The X position of the point.</summary>
		TNumber X { get; }

		/// <summary>The Y position of the point.</summary>
		TNumber Y { get; }
		#endregion
	}
	#endregion
}
