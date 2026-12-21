namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the known colorspace color primaries, as described by <see href="https://www.itu.int/rec/T-REC-H.273-201612-S/en"/>.
	/// </summary>
	/// <remarks>
	/// The color primaries and white point are a definition of the colors in the color space relative to the standard XYZ colorspace.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_ColorPrimaries</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ColorPrimaries"/>.
	/// </remarks>
	public enum ColorPrimaries : uint
	{
		/// <summary>Unknown color primaries.</summary>
		Unknown,

		/// <summary>The <c>ITU-R BT.709-6</c> color primaries.</summary>
		BT709 = 1,

		/// <summary>The color primaries are unspecified.</summary>
		Unspecified = 2,

		/// <summary>The <c>ITU-R BT.470-6 System M</c> color primaries.</summary>
		BT470M = 4,

		/// <summary>The <c>ITU-R BT.470-6 System B, G / ITU-R BT.601-7 625</c> color primaries.</summary>
		BT470BG = 5,

		/// <summary>The <c>ITU-R BT.601-7 525, SMPTE 170M</c> color primaries.</summary>
		BT601 = 6,

		/// <summary>The <c>SMPTE 240M</c> color primaries.</summary>
		/// <remarks>This is functionally the same as the <see cref="BT601"/> color primaries.</remarks>
		SMPTE240 = 7,

		/// <summary>The generic film (color filters using Illuminant C) color primaries.</summary>
		GenericFilm = 8,

		/// <summary>The <c>ITU-R BT.2020-2 / ITU-R BT.2100-0</c> color primaries.</summary>
		BT2020 = 9,

		/// <summary>The <c>SMPTE ST 428-1</c> color primaries.</summary>
		XYZ = 10,

		/// <summary>The <c>SMPTE RP 431-2</c> color primaries.</summary>
		SMPTE431 = 11,

		/// <summary>The <c>SMPTE EG 432-1 / DCI P3</c> color primaries.</summary>
		SMPTE432 = 12,

		/// <summary>The <c>EBU Tech. 3213-E</c> color primaries.</summary>
		EBU3213 = 22,

		/// <summary>Custom color primaries.</summary>
		Custom = 31,
	}
	#endregion
}

