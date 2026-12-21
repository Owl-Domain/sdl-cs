namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a colorspace chroma sample location.
	/// </summary>
	/// <remarks>
	/// When the color information in <see cref="ColorType.YCbCr"/> is compressed, the Y pixels are left at full resolution
	/// and each Cr and Cb pixel represents an average of the color information in a block of Y pixels.
	/// The chroma location determines where in that block of pixels the color information is coming from.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_ChromaLocation</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ChromaLocation"/>.
	/// </remarks>
	public enum ChromaLocation : uint
	{
		/// <summary>RGB colorspace, no chroma sampling.</summary>
		None,

		/// <summary>
		/// In MPEG-2, MPEG-4, and AVC, Cb and Cr are taken on midpoint of the left-edge of the 2x2 square. In other words,
		/// they have the same horizontal location as the top-left pixel, but is shifted one-half pixel down vertically.
		/// </summary>
		Left = 1,

		/// <summary>
		/// In JPEG/JFIF, H.261, and MPEG-1, Cb and Cr are taken at the center of the 2x2 square. In other words,
		/// they are offset one-half pixel to the right and one-half pixel down compared to the top-left pixel.
		/// </summary>
		Center = 2,

		/// <summary>
		/// In HEVC for BT.2020 and BT.2100 content (in particular on Blu-rays), Cb and Cr are sampled
		/// at the same location as the group's top-left Y pixel ("co-sited", "co-located").
		/// </summary>
		TopLeft = 3,
	}
	#endregion
}

