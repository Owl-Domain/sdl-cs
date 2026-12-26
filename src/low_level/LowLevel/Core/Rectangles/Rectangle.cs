namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a rectangle made out of integers, with the origin at the upper-left corner.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_Rect</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Rect"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct Rectangle : IRectangle<Rectangle, Point, Size, int>
	{
		#region Fields
		private readonly int _x, _y, _width, _height;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly int X => _x;

		/// <inheritdoc/>
		public readonly int Y => _y;

		/// <inheritdoc/>
		public readonly int Width => _width;

		/// <inheritdoc/>
		public readonly int Height => _height;

		/// <inheritdoc/>
		public readonly Point Position => new(X, Y);

		/// <inheritdoc/>
		public readonly Size Size => new(Width, Height);

		/// <inheritdoc/>
		public readonly bool IsEmpty => Width <= 0 || Height <= 0;

		/// <inheritdoc/>
		public readonly int Left => X;

		/// <inheritdoc/>
		public readonly int Right => X + Width;

		/// <inheritdoc/>
		public readonly int Top => Y;

		/// <inheritdoc/>
		public readonly int Bottom => Y + Height;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Rectangle"/>.</summary>
		/// <param name="x">The X position of the top-left corner of the rectangle.</param>
		/// <param name="y">The Y position of the top-left corner of the rectangle.</param>
		/// <param name="width">The width of the rectangle.</param>
		/// <param name="height">The height of the rectangle.</param>
		public Rectangle(int x, int y, int width, int height)
		{
			_x = x;
			_y = y;
			_width = width;
			_height = height;
		}

		/// <summary>Creates a new <see cref="Rectangle"/>.</summary>
		/// <param name="position">The position of the rectangle.</param>
		/// <param name="size">The size of the rectangle.</param>
		public Rectangle(Point position, Size size)
		{
			_x = position.X;
			_y = position.Y;
			_width = size.Width;
			_height = size.Height;
		}
		#endregion

		#region Methods
		/// <inheritdoc/>
		/// <remarks>A rectangle of <c>1x1</c> size is considered to have the <c>(0, 0)</c> point inside it, but not the <c>(0, 1)</c> point.</remarks>
		public bool HasPoint(int x, int y)
		{
			return
				x >= Left && x < Right &&
				y >= Top && y < Bottom;
			;
		}

		/// <inheritdoc/>
		/// <remarks>A rectangle of <c>1x1</c> size is considered to have the <c>(0, 0)</c> point inside it, but not the <c>(0, 1)</c> point.</remarks>
		public bool HasPoint(Point point) => HasPoint(point.X, point.Y);

		/// <inheritdoc/>
		public bool Union(Rectangle other, out Rectangle result) => GetRectangleUnion(this, other, out result);

		/// <inheritdoc/>
		public bool Intersects(Rectangle other) => HasRectangleIntersection(this, other);

		/// <inheritdoc/>
		public bool Intersects(ref int x1, ref int y1, ref int x2, ref int y2) => GetRectangleAndLineIntersection(this, ref x1, ref y1, ref x2, ref y2);

		/// <inheritdoc/>
		public bool Intersects(ref Point start, ref Point end) => GetRectangleAndLineIntersection(this, ref start, ref end);

		/// <inheritdoc/>
		public bool Equals(Rectangle other)
		{
			return
				X == other.X &&
				Y == other.Y &&
				Width == other.Width &&
				Height == other.Height
			;
		}

		/// <inheritdoc/>
		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is Rectangle other)
				return Equals(other);

			return false;
		}

		/// <inheritdoc/>
		public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);

		/// <inheritdoc/>
		public override string ToString() => $"{X}, {Y} {Width}x{Height}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="rectangle"/> to its floating point representation.</summary>
		/// <param name="rectangle">The rectangle to convert.</param>
		public static explicit operator FRectangle(Rectangle rectangle) => new(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for equality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator ==(Rectangle left, Rectangle right) => left.Equals(right);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for inequality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are not considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator !=(Rectangle left, Rectangle right) => left.Equals(right) is false;
		#endregion
	}
	#endregion
}
