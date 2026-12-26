namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a contract for rectangles.
	/// </summary>
	/// <typeparam name="TSelf">The type of the rectangle itself.</typeparam>
	/// <typeparam name="TPoint">The type of the point that the rectangle is related to.</typeparam>
	/// <typeparam name="TSize">The type of the size that the rectangle is related to.</typeparam>
	/// <typeparam name="TNumber">The type of the values that the rectangle, point and size is made out of.</typeparam>
	public interface IRectangle<TSelf, TPoint, TSize, TNumber> :
#if NET7_0_OR_GREATER
		IEqualityOperators<TSelf, TSelf, bool>,
#endif
		IEquatable<TSelf>
		where TSelf : unmanaged, IEqualityOperators<TSelf, TSelf, bool>
		where TPoint : unmanaged, IPoint<TPoint, TNumber>
		where TSize : unmanaged, ISize<TSize, TNumber>
		where TNumber : unmanaged, INumber<TNumber>
	{
		#region Properties
		/// <summary>The X position of the top-left corner of the rectangle.</summary>
		TNumber X { get; }

		/// <summary>The Y position of the top-left corner of the rectangle.</summary>
		TNumber Y { get; }

		/// <summary>The width of the rectangle.</summary>
		TNumber Width { get; }

		/// <summary>The height of the rectangle.</summary>
		TNumber Height { get; }

		/// <summary>The position of the top-left corner of the rectangle.</summary>
		TPoint Position { get; }

		/// <summary>The size of the rectangle.</summary>
		TSize Size { get; }

		/// <summary>Whether the rectangle is empty size-wise in at least one axis.</summary>
		bool IsEmpty { get; }

		/// <summary>The X coordinate of the left side of the rectangle.</summary>
		TNumber Left { get; }

		/// <summary>The X coordinate of the right side of the rectangle.</summary>
		TNumber Right { get; }

		/// <summary>The Y coordinate of the top side of the rectangle.</summary>
		TNumber Top { get; }

		/// <summary>The Y coordinate of the bottom side of the rectangle.</summary>
		TNumber Bottom { get; }
		#endregion

		#region Methods
		/// <summary>Checks whether the current rectangle contains the given point.</summary>
		/// <param name="x">The X position of the point to check for.</param>
		/// <param name="y">The Y position of the point to check for.</param>
		/// <returns><see langword="true"/> whether the current rectangle contains the given point, <see langword="false"/> otherwise.</returns>
		bool HasPoint(TNumber x, TNumber y);

		/// <summary>Checks whether the current rectangle contains the given <paramref name="point"/>.</summary>
		/// <param name="point">The point to check for.</param>
		/// <returns><see langword="true"/> whether the current rectangle contains the given <paramref name="point"/>, <see langword="false"/> otherwise.</returns>
		bool HasPoint(TPoint point);

		/// <summary>Creates the union of the current and the <paramref name="other"/> rectangle.</summary>
		/// <param name="other">The other rectangle to create the union from.</param>
		/// <param name="result">The union of the current and <paramref name="other"/> rectangles.</param>
		/// <returns><see langword="true"/> on success, <see langword="false"/> otherwise, call <see cref="GetError"/> for more information.</returns>
		bool Union(TSelf other, out TSelf result);

		/// <summary>Checks whether the current and the <paramref name="other"/> rectangle intersect.</summary>
		/// <param name="other">The other rectangle to check.</param>
		/// <returns><see langword="true"/> if the current and the <paramref name="other"/> rectangle intersect, <see langword="false"/> otherwise.</returns>
		bool Intersects(TSelf other);

		/// <summary>Calculates the intersection of the current rectangle and the given points.</summary>
		/// <param name="x1">The starting X coordinate of the line.</param>
		/// <param name="y1">The starting Y coordinate of the line.</param>
		/// <param name="x2">The ending X coordinate of the line.</param>
		/// <param name="y2">The ending Y coordinate of the line.</param>
		/// <returns><see langword="true"/> if there's an intersection, <see langword="false"/> otherwise.</returns>
		/// <remarks>
		/// This function is used to clip a line segment to a rectangle.
		/// A line segment contained entirely within the rectangle or that does not intersect will remain unchanged.
		/// A line segment that crosses the rectangle at either or both ends will be clipped to the boundary of the rectangle and the new
		/// coordinates saved in <paramref name="x1"/>, <paramref name="y1"/>, <paramref name="x2"/> and <paramref name="y2"/> as necessary.
		/// </remarks>
		bool Intersects(ref TNumber x1, ref TNumber y1, ref TNumber x2, ref TNumber y2);

		/// <summary>Calculates the intersection of the current rectangle and the given points.</summary>
		/// <param name="start">The start of the line.</param>
		/// <param name="end">The end of the line.</param>
		/// <returns><see langword="true"/> if there's an intersection, <see langword="false"/> otherwise.</returns>
		/// <remarks>
		/// This function is used to clip a line segment to a rectangle.
		/// A line segment contained entirely within the rectangle or that does not intersect will remain unchanged.
		/// A line segment that crosses the rectangle at either or both ends will be clipped to the boundary of the rectangle
		/// and the new coordinates saved in the <paramref name="start"/> and <paramref name="end"/>points as necessary.
		/// </remarks>
		bool Intersects(ref TPoint start, ref TPoint end);
		#endregion
	}
	#endregion
}
