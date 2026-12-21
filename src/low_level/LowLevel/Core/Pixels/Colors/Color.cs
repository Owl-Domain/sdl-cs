namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a color as RGBA components.
	/// </summary>
	/// <remarks>
	/// The bits of this structure can be directly reinterpreted as an integer packed color which uses <see cref="PixelFormatExtensions.get_RGBA32"/> format
	/// (<see cref="PixelFormat.ABGR8888"/> on little-endian systems, and <see cref="PixelFormat.RGBA8888"/> on big-endian systems).<br/>
	/// <br/>
	/// This struct is available since SDL 3.2.0 as <c>SDL_Color</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Color"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct Color
	{
		#region Constants
		/// <summary>A fully opaque 8-bit alpha value.</summary>
		/// <remarks>
		/// This constants is available since SDL 3.2.0 as <c>SDL_ALPHA_OPAQUE</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ALPHA_OPAQUE"/>.
		/// </remarks>
		public const byte AlphaOpaque = 255;

		/// <summary>A fully transparent 8-bit alpha value.</summary>
		/// <remarks>
		/// This constants is available since SDL 3.2.0 as <c>SDL_ALPHA_TRANSPARENT</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ALPHA_TRANSPARENT"/>.
		/// </remarks>
		public const byte AlphaTransparent = 0;
		#endregion

		#region Fields
		/// <summary>The red channel value.</summary>
		public readonly byte Red;

		/// <summary>The blue channel value.</summary>
		public readonly byte Green;

		/// <summary>The blue channel value.</summary>
		public readonly byte Blue;

		/// <summary>The alpha channel value.</summary>
		public readonly byte Alpha;
		#endregion

		#region Properties
		/// <summary>The current color as a floating-point <see cref="FColor"/>.</summary>
		public readonly FColor ToFColor => new(this);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Color"/>.</summary>
		/// <param name="red">The red channel value.</param>
		/// <param name="green">The green channel value.</param>
		/// <param name="blue">The blue channel value.</param>
		/// <param name="alpha">The alpha channel value, fully opaque by default.</param>
		public Color(byte red, byte green, byte blue, byte alpha = AlphaOpaque)
		{
			Red = red;
			Green = green;
			Blue = blue;
			Alpha = alpha;
		}

		/// <summary>Creates a new <see cref="Color"/>.</summary>
		/// <param name="color">The floating-point color to convert to the 8-bit color.</param>
		public Color(FColor color)
		{
			Red = (byte)(color.Red * byte.MaxValue);
			Green = (byte)(color.Green * byte.MaxValue);
			Blue = (byte)(color.Blue * byte.MaxValue);
			Alpha = (byte)(color.Alpha * byte.MaxValue);
		}
		#endregion

		#region Methods
		/// <summary>Converts the color to a hex string representation (as RGBA).</summary>
		/// <returns>The hex string representation of the color (as RGBA).</returns>
		public override string ToString()
		{
			if (Alpha is AlphaOpaque)
				return $"#{Red:x2}{Green:x2}{Blue:x2}";

			return $"#{Red:x2}{Green:x2}{Blue:x2}{Alpha:x2}";
		}
		#endregion
	}
	#endregion
}
