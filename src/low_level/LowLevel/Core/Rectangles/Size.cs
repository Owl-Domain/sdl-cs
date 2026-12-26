namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a size made out of integers.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_Size</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Size"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct Size : ISize<Size, int>
	{
		#region Fields
		private readonly int _width, _height;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly int Width => _width;

		/// <inheritdoc/>
		public readonly int Height => _height;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Size"/>.</summary>
		/// <param name="width">The width position.</param>
		/// <param name="height">The height position.</param>
		public Size(int width, int height)
		{
			_width = width;
			_height = height;
		}
		#endregion

		#region Methods
		/// <inheritdoc/>
		public bool Equals(Size other)
		{
			return
				Width == other.Width &&
				Height == other.Height
			;
		}

		/// <inheritdoc/>
		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is Size other)
				return Equals(other);

			return false;
		}

		/// <inheritdoc/>
		public override int GetHashCode() => HashCode.Combine(Width, Height);

		/// <inheritdoc/>
		public override string ToString() => $"{Width}, {Height}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="size"/> to its floating size representation.</summary>
		/// <param name="size">The size to convert.</param>
		public static explicit operator FSize(Size size) => new(size.Width, size.Height);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for equality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator ==(Size left, Size right) => left.Equals(right);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for inequality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are not considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator !=(Size left, Size right) => left.Equals(right) is false;
		#endregion
	}
	#endregion
}
