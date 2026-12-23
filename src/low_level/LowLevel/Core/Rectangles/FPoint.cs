namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a point made out of floating point numbers.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_FPoint</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_FPoint"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct FPoint : IPoint<FPoint, float>
	{
		#region Fields
		private readonly float _x, _y;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly float X => _x;

		/// <inheritdoc/>
		public readonly float Y => _y;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="FPoint"/>.</summary>
		/// <param name="x">The X position of the point.</param>
		/// <param name="y">The Y position of the point.</param>
		public FPoint(float x, float y)
		{
			_x = x;
			_y = y;
		}
		#endregion

		#region Methods
		/// <inheritdoc/>
		public bool Equals(FPoint other)
		{
			return
				X == other.X &&
				Y == other.Y
			;
		}

		/// <inheritdoc/>
		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is FPoint other)
				return Equals(other);

			return false;
		}

		/// <inheritdoc/>
		public override int GetHashCode() => HashCode.Combine(X, Y);

		/// <inheritdoc/>
		public override string ToString() => $"{X}, {Y}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="point"/> to its integer representation.</summary>
		/// <param name="point">The point to convert.</param>
		public static explicit operator Point(FPoint point) => new((int)point.X, (int)point.Y);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for equality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator ==(FPoint left, FPoint right) => left.Equals(right);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for inequality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are not considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator !=(FPoint left, FPoint right) => left.Equals(right) is false;
		#endregion
	}
	#endregion
}
