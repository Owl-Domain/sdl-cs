namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a size made out of floating size numbers.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_FSize</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_FSize"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct FSize : ISize<FSize, float>
	{
		#region Fields
		private readonly float _width, _height;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly float Width => _width;

		/// <inheritdoc/>
		public readonly float Height => _height;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="FSize"/>.</summary>
		/// <param name="width">The width value.</param>
		/// <param name="height">The height value.</param>
		public FSize(float width, float height)
		{
			_width = width;
			_height = height;
		}
		#endregion

		#region Methods
		/// <inheritdoc/>
		public bool Equals(FSize other)
		{
			return
				Width == other.Width &&
				Height == other.Height
			;
		}

		/// <inheritdoc/>
		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is FSize other)
				return Equals(other);

			return false;
		}

		/// <inheritdoc/>
		public override int GetHashCode() => HashCode.Combine(Width, Height);

		/// <inheritdoc/>
		public override string ToString() => $"{Width}, {Height}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="size"/> to its integer representation.</summary>
		/// <param name="size">The size to convert.</param>
		public static explicit operator Size(FSize size) => new((int)size.Width, (int)size.Height);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for equality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator ==(FSize left, FSize right) => left.Equals(right);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for inequality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are not considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator !=(FSize left, FSize right) => left.Equals(right) is false;
		#endregion
	}
	#endregion
}
