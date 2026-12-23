namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a point made out of integers.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_Point</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Point"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct Point : IPoint<Point, int>
	{
		#region Fields
		private readonly int _x, _y;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly int X => _x;

		/// <inheritdoc/>
		public readonly int Y => _y;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Point"/>.</summary>
		/// <param name="x">The X position of the point.</param>
		/// <param name="y">The X position of the point.</param>
		public Point(int x, int y)
		{
			_x = x;
			_y = y;
		}
		#endregion

		#region Methods
		/// <inheritdoc/>
		public bool Equals(Point other)
		{
			return
				X == other.X &&
				Y == other.Y
			;
		}

		/// <inheritdoc/>
		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is Point other)
				return Equals(other);

			return false;
		}

		/// <inheritdoc/>
		public override int GetHashCode() => HashCode.Combine(X, Y);

		/// <inheritdoc/>
		public override string ToString() => $"{X}, {Y}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="point"/> to its floating point representation.</summary>
		/// <param name="point">The point to convert.</param>
		public static explicit operator FPoint(Point point) => new(point.X, point.Y);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for equality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator ==(Point left, Point right) => left.Equals(right);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for inequality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are not considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator !=(Point left, Point right) => left.Equals(right) is false;
		#endregion
	}
	#endregion
}
