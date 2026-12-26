namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a rectangle made out of floating-point numbers, with the origin at the upper-left corner.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_FRect</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_FRect"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct FRectangle : IRectangle<FRectangle, FPoint, FSize, float>
	{
		#region Fields
		private readonly float _x, _y, _width, _height;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly float X => _x;

		/// <inheritdoc/>
		public readonly float Y => _y;

		/// <inheritdoc/>
		public readonly float Width => _width;

		/// <inheritdoc/>
		public readonly float Height => _height;

		/// <inheritdoc/>
		public readonly FPoint Position => new(X, Y);

		/// <inheritdoc/>
		public readonly FSize Size => new(Width, Height);

		/// <inheritdoc/>
		/// <remarks>For consistency with SDL, this will allow zero sized rectangles.</remarks>
		public readonly bool IsEmpty => Width < 0 || Height < 0;

		/// <inheritdoc/>
		public readonly float Left => X;

		/// <inheritdoc/>
		public readonly float Right => X + Width;

		/// <inheritdoc/>
		public readonly float Top => Y;

		/// <inheritdoc/>
		public readonly float Bottom => Y + Height;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="FRectangle"/>.</summary>
		/// <param name="x">The X position of the top-left corner of the rectangle.</param>
		/// <param name="y">The Y position of the top-left corner of the rectangle.</param>
		/// <param name="width">The width of the rectangle.</param>
		/// <param name="height">The height of the rectangle.</param>
		public FRectangle(float x, float y, float width, float height)
		{
			_x = x;
			_y = y;
			_width = width;
			_height = height;
		}

		/// <summary>Creates a new <see cref="FRectangle"/>.</summary>
		/// <param name="position">The position of the rectangle.</param>
		/// <param name="size">The size of the rectangle.</param>
		public FRectangle(FPoint position, FSize size)
		{
			_x = position.X;
			_y = position.Y;
			_width = size.Width;
			_height = size.Height;
		}
		#endregion

		#region Methods
		/// <inheritdoc/>
		/// <remarks>A rectangle of <c>1x1</c> size is considered to have the <c>(0, 0)</c> and <c>(0, 1)</c> points inside it, but not the <c>(0, 2)</c> point.</remarks>
		public bool HasPoint(float x, float y)
		{
			return
				x >= Left && x <= Right &&
				y >= Top && y <= Bottom;
			;
		}

		/// <inheritdoc/>
		/// <remarks>A rectangle of <c>1x1</c> size is considered to have the <c>(0, 0)</c> and <c>(0, 1)</c> points inside it, but not the <c>(0, 2)</c> point.</remarks>
		public bool HasPoint(FPoint point) => HasPoint(point.X, point.Y);

		/// <inheritdoc/>
		public bool Union(FRectangle other, out FRectangle result) => GetRectangleUnion(this, other, out result);

		/// <inheritdoc/>
		public bool Intersects(FRectangle other) => HasRectangleIntersection(this, other);

		/// <inheritdoc/>
		public bool Intersects(ref float x1, ref float y1, ref float x2, ref float y2) => GetRectangleAndLineIntersection(this, ref x1, ref y1, ref x2, ref y2);

		/// <inheritdoc/>
		public bool Intersects(ref FPoint start, ref FPoint end) => GetRectangleAndLineIntersection(this, ref start, ref end);

		/// <summary>Checks whether the current rectangle is equal to the <paramref name="other"/> rectangle, within the allowed <paramref name="epsilon"/>.</summary>
		/// <param name="other">The other rectangle to check against.</param>
		/// <param name="epsilon">The epsilon value for the comparison.</param>
		/// <returns>
		/// <see langword="true"/> if the current rectangle is considered equal to the
		/// <paramref name="other"/> rectangle, within the allowed <paramref name="epsilon"/>.
		/// </returns>
		public bool Equals(FRectangle other, float epsilon)
		{
			return
			 	(float.Abs(X - other.X) <= epsilon) &&
				(float.Abs(Y - other.Y) <= epsilon) &&
				(float.Abs(Width - other.Width) <= epsilon) &&
				(float.Abs(Height - other.Height) <= epsilon)
			;
		}

		/// <inheritdoc/>
		public bool Equals(FRectangle other) => Equals(other, float.Epsilon);

		/// <inheritdoc/>
		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is FRectangle other)
				return Equals(other);

			return false;
		}

		/// <inheritdoc/>
		public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);

		/// <inheritdoc/>
		public override string ToString() => $"{X}, {Y} {Width}x{Height}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="rectangle"/> to its integer representation.</summary>
		/// <param name="rectangle">The rectangle to convert.</param>
		public static explicit operator Rectangle(FRectangle rectangle)
		{
			return new(
				(int)rectangle.X,
				(int)rectangle.Y,
				(int)rectangle.Width,
				(int)rectangle.Height
			);
		}

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for equality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator ==(FRectangle left, FRectangle right) => left.Equals(right);

		/// <summary>Compares the <paramref name="left"/> and <paramref name="right"/> values for inequality.</summary>
		/// <param name="left">The left value.</param>
		/// <param name="right">The right value.</param>
		/// <returns><see langword="true"/> if the <paramref name="left"/> and <paramref name="right"/> values are not considered equal, <see langword="false"/> otherwise.</returns>
		public static bool operator !=(FRectangle left, FRectangle right) => left.Equals(right) is false;
		#endregion
	}
	#endregion
}
