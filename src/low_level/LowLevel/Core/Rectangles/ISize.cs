namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a contract for sizes.
	/// </summary>
	/// <typeparam name="TSelf">The type of the size itself.</typeparam>
	/// <typeparam name="TNumber">The type of the values that the size is made out of.</typeparam>
	public interface ISize<TSelf, out TNumber> :
#if NET7_0_OR_GREATER
		IEqualityOperators<TSelf, TSelf, bool>,
#endif
		IEquatable<TSelf>
		where TSelf : unmanaged, IEqualityOperators<TSelf, TSelf, bool>
		where TNumber : unmanaged, INumber<TNumber>
	{
		#region Properties
		/// <summary>The width value.</summary>
		TNumber Width { get; }

		/// <summary>The height value.</summary>
		TNumber Height { get; }
		#endregion
	}
	#endregion
}
