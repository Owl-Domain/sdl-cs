namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the known colorspace transfer characteristics, as described by <see href="https://www.itu.int/rec/T-REC-H.273-201612-S/en"/>.
	/// </summary>
	/// <remarks>
	/// The transfer characteristic, or opto-electrical transfer function (OETF), is the way a color
	/// is converted from mathematically linear space into a non-linear output signals.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_TransferCharacteristics</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_TransferCharacteristics"/>.
	/// </remarks>
	public enum TransferCharacteristics : uint
	{
		/// <summary>Unknown color range.</summary>
		Unknown,

		/// <summary>The <c>Rec. ITU-R BT.709-6 / ITU-R BT1361</c> transfer characteristics.</summary>
		BT709 = 1,

		/// <summary>The transfer characteristics are unspecified.</summary>
		Unspecified = 2,

		/// <summary>The <c>ITU-R BT.470-6 System M / ITU-R BT1700 625 PAL &amp; SECAM</c> transfer characteristics.</summary>
		Gamma22 = 4,

		/// <summary>The <c>ITU-R BT.470-6 System B, G</c> transfer characteristics.</summary>
		Gamma28 = 5,

		/// <summary>The <c>SMPTE ST 170M / ITU-R BT.601-7 525 or 625</c> transfer characteristics.</summary>
		BT601 = 6,

		/// <summary>The <c>SMPTE ST 240M</c> transfer characteristics.</summary>
		SMPTE240 = 7,

		/// <summary>Linear transfer characteristics.</summary>
		Linear = 8,

		/// <summary>Log(100) transfer characteristics.</summary>
		Log100 = 9,

		/// <summary>Log(100) -> square-root(10) transfer characteristics.</summary>
		Log100_Sqrt10 = 10,

		/// <summary>The <c>IEC 61966-2-4</c> transfer characteristics.</summary>
		IEC61966 = 11,

		/// <summary>The <c>ITU-R BT1361 Extended Color Gamut</c> transfer characteristics.</summary>
		BT1361 = 12,

		/// <summary>The <c>IEC 61966-2-1 (sRGB or sYCC)</c> transfer characteristics.</summary>
		SRGB = 13,

		/// <summary>The <c>ITU-R BT2020</c> for 10-bit system transfer characteristics.</summary>
		BT2020_10Bit = 14,

		/// <summary>The <c>ITU-R BT2020</c> 12-bit system transfer characteristics.</summary>
		BT2020_12Bit = 15,

		/// <summary>The <c>SMPTE ST 2084</c> for 10, 12, 14 and 16-bit systems, transfer characteristics.</summary>
		PQ = 16,

		/// <summary>The <c>SMPTE ST 428-1</c> transfer characteristics.</summary>
		SMPTE428 = 17,

		/// <summary>The <c>ARIB STD-B67</c>, known as "hybrid log-gamma" (HLG), transfer characteristics.</summary>
		HLG = 18,

		/// <summary>Custom transfer characteristics.</summary>
		Custom = 31,
	}
	#endregion
}

