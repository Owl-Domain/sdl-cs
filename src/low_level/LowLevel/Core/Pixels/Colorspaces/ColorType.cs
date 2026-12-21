namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a colorspace color type.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_ColorType</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ColorType"/>.
	/// </remarks>
	public enum ColorType : uint
	{
		/// <summary>Unknown color type.</summary>
		Unknown,

		/// <summary>The RGB (red, green, blue) color type.</summary>
		/// <remarks>
		/// RGB colors consist of red, green, and blue channels of color that are added together to represent the colors we see on the screen.<br/>
		/// <br/>
		/// See: <see href="https://en.wikipedia.org/wiki/RGB_color_model"/>.
		/// </remarks>
		Rgb = 1,

		/// <summary>The YCbCr color type.</summary>
		/// <remarks>
		/// YCbCr colors represent colors as a Y luma brightness component and red and blue chroma color offsets.
		/// This color representation takes advantage of the fact that the human eye is more sensitive to brightness than the color in an image.
		/// The Cb and Cr components are often compressed and have lower resolution than the luma component.<br/>
		/// See: <see href="https://en.wikipedia.org/wiki/YCbCr"/>.
		/// </remarks>
		YCbCr = 2,
	}
	#endregion
}
