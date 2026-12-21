namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a colorspace color range, as described by <see href="https://www.itu.int/rec/R-REC-BT.2100-2-201807-I/en"/> (dead link?).
	/// </summary>
	/// <remarks>
	/// The color range defines how much of the pixel to use when converting a pixel into a color on the display.
	/// When the full color range is used, the entire numeric range of the pixel bits is significant.
	/// When narrow color range is used, for historical reasons, the pixel uses only a portion of the numeric range to represent colors.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_ColorRange</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ColorRange"/>.
	/// </remarks>
	public enum ColorRange : uint
	{
		/// <summary>Unknown color range.</summary>
		Unknown,

		/// <summary>Narrow range, e.g. <c>16-235</c> for 8-bit RGB and luma, and <c>16-240</c> for 8-bit chroma.</summary>
		Limited = 1,

		/// <summary>Full range, e.g. <c>0-255</c> for 8-bit RGB and luma, and <c>1-255</c> for 8-bit chroma.</summary>
		Full = 2,
	}
	#endregion
}

