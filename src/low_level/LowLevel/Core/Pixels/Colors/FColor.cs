namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a color as floating-point RGBA components.
	/// </summary>
	/// <remarks>
	/// The bits of this structure can be directly reinterpreted as a float-packed color which uses the <see cref="PixelFormat.RGBA128F"/> format.<br/>
	/// <br/>
	/// This struct is available since SDL 3.2.0 as <c>SDL_FColor</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_FColor"/>.
	/// </remarks>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct FColor
	{
		#region Constants
		/// <summary>A fully opaque floating-point alpha value.</summary>
		/// <remarks>
		/// This constants is available since SDL 3.2.0 as <c>SDL_ALPHA_OPAQUE_FLOAT</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ALPHA_OPAQUE_FLOAT"/>.
		/// </remarks>
		public const float AlphaOpaque = 1.0f;

		/// <summary>A fully transparent floating-point alpha value.</summary>
		/// <remarks>
		/// This constants is available since SDL 3.2.0 as <c>SDL_ALPHA_TRANSPARENT_FLOAT</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ALPHA_TRANSPARENT_FLOAT"/>.
		/// </remarks>
		public const float AlphaTransparent = 0.0f;
		#endregion

		#region Fields
		/// <summary>The red channel value.</summary>
		public readonly float Red;

		/// <summary>The blue channel value.</summary>
		public readonly float Green;

		/// <summary>The blue channel value.</summary>
		public readonly float Blue;

		/// <summary>The alpha channel value.</summary>
		public readonly float Alpha;
		#endregion

		#region Properties
		/// <summary>The current color as an 8-bit <see cref="Color"/>.</summary>
		public readonly Color ToColor => new(this);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="FColor"/>.</summary>
		/// <param name="red">The red channel value.</param>
		/// <param name="green">The green channel value.</param>
		/// <param name="blue">The blue channel value.</param>
		/// <param name="alpha">The alpha channel value, fully opaque by default.</param>
		public FColor(float red, float green, float blue, float alpha = AlphaOpaque)
		{
			Red = red;
			Green = green;
			Blue = blue;
			Alpha = alpha;
		}

		/// <summary>Creates a new <see cref="FColor"/>.</summary>
		/// <param name="color">The 8-bit color to convert to the floating-point color.</param>
		public FColor(Color color)
		{
			Red = (float)color.Red / byte.MaxValue;
			Green = (float)color.Green / byte.MaxValue;
			Blue = (float)color.Blue / byte.MaxValue;
			Alpha = (float)color.Alpha / byte.MaxValue;
		}
		#endregion

		#region Methods
		/// <summary>Converts the color to a hex string representation (as RGBA).</summary>
		/// <returns>The hex string representation of the color (as RGBA).</returns>
		public override string ToString() => ToColor.ToString();
		#endregion
	}
	#endregion
}
