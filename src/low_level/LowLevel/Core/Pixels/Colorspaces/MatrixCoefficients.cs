namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the known colorspace matrix coefficients, as described by <see href="https://www.itu.int/rec/T-REC-H.273-201612-S/en"/>.
	/// </summary>
	/// <remarks>
	/// Used when converting between <see cref="ColorType.YCbCr"/> and <see cref="ColorType.Rgb"/> colorspaces.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_MatrixCoefficients</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MatrixCoefficients"/>.
	/// </remarks>
	public enum MatrixCoefficients : uint
	{
		/// <summary>Identity matrix coefficient.</summary>
		Identity,

		/// <summary>The <c>ITU-R BT.709-6</c> matrix coefficient.</summary>
		BT709 = 1,

		/// <summary>An unspecified matrix coefficient.</summary>
		Unspecified = 2,

		/// <summary>The <c>US FCC Title 47</c> matrix coefficient.</summary>
		FCC = 4,

		/// <summary>The <c>TU-R BT.470-6 System B, G / ITU-R BT.601-7 625</c> matrix coefficient.</summary>
		/// <remarks>Functionally this is the same as the <see cref="BT601"/> matrix coefficient.</remarks>
		BT470BG = 5,

		/// <summary>The <c>ITU-R BT.601-7 525</c> matrix coefficient.</summary>
		BT601 = 6,

		/// <summary>The <c>SMPTE 240M</c> matrix coefficient.</summary>
		SMPTE240 = 7,

		/// <summary>The <c>YCgCo</c> matrix coefficient.</summary>
		YCgCo = 8,

		/// <summary>The <c>ITU-R BT.2020-2</c> non-constant luminance matrix coefficient.</summary>
		BT2020_NCL = 9,

		/// <summary>The <c>ITU-R BT.2020-2</c> constant luminance matrix coefficient.</summary>
		BT2020_CL = 10,

		/// <summary>The <c>SMPTE ST 2085</c> matrix coefficient.</summary>
		SMPTE2085 = 11,

		/// <summary>The chroma derived non-constant luminance matrix coefficient.</summary>
		ChromaDerivedNCL = 12,

		/// <summary>The chroma derived constant luminance matrix coefficient.</summary>
		ChromaDerivedCL = 13,

		/// <summary>The <c>ITU-R BT.2100-0 ICTCP</c> matrix coefficient.</summary>
		ICtCp = 14,

		/// <summary>A custom matrix coefficient.</summary>
		Custom = 31,
	}
	#endregion
}

