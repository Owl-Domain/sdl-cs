namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a colorspace definition.
	/// </summary>
	/// <remarks>
	/// Since similar colorspaces may vary in their details (matrix, transfer function, etc.), this is not an exhaustive list,
	/// but rather a representative sample of the kinds of colorspaces supported in SDL.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_Colorspace</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Colorspace"/>.
	/// </remarks>
	public enum Colorspace : uint
	{
		/// <summary>Unknown color definition.</summary>
		Unknown,

		/// <summary>sRGB is a gamma corrected colorspace, and the default colorspace for SDL rendering and 8-bit RGB surfaces.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.RGB, ColorRange.Full, ColorPrimaries.BT709, TransferCharacteristics.SRGB, MatrixCoefficients.Identity, ChromaLocation.None)</c>.</remarks>
		SRGB = 0x120005a0u,

		/// <summary>
		/// This is a linear colorspace and the default colorspace for floating point surfaces.
		/// On Windows this is the scRGB colorspace, and on Apple platforms this is kCGColorSpaceExtendedLinearSRGB for EDR content.
		/// </summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.RGB, ColorRange.Full, ColorPrimaries.BT709, TransferCharacteristics.Linear, MatrixCoefficients.Identity, ChromaLocation.None)</c>.</remarks>
		SRGB_Linear = 0x12000500u,

		/// <summary>HDR10 is a non-linear HDR colorspace and the default colorspace for 10-bit surfaces.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.RGB, ColorRange.Full, ColorPrimaries.BT2020, TransferCharacteristics.PQ, MatrixCoefficients.Identity, ChromaLocation.None)</c>.</remarks>
		HDR10 = 0x12002600u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_FULL_G22_NONE_P709_X601</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Full, ColorPrimaries.BT709, TransferCharacteristics.BT601, MatrixCoefficients.BT601, ChromaLocation.None)</c>.</remarks>
		Jpeg = 0x220004c6u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_STUDIO_G22_LEFT_P601</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Limited, ColorPrimaries.BT601, TransferCharacteristics.BT601, MatrixCoefficients.BT601, ChromaLocation.Left)</c>.</remarks>
		BT601_Limited = 0x211018c6u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_STUDIO_G22_LEFT_P601</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Full, ColorPrimaries.BT601, TransferCharacteristics.BT601, MatrixCoefficients.BT601, ChromaLocation.Left)</c>.</remarks>
		BT601_Full = 0x221018c6u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_STUDIO_G22_LEFT_P709</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Limited, ColorPrimaries.BT709, TransferCharacteristics.BT709, MatrixCoefficients.BT709, ChromaLocation.Left)</c>.</remarks>
		BT709_Limited = 0x21100421u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_STUDIO_G22_LEFT_P709</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Full, ColorPrimaries.BT709, TransferCharacteristics.BT709, MatrixCoefficients.BT709, ChromaLocation.Left)</c>.</remarks>
		BT709_Full = 0x22100421u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_STUDIO_G22_LEFT_P2020</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Limited, ColorPrimaries.BT2020, TransferCharacteristics.PQ, MatrixCoefficients.BT2020_NCL, ChromaLocation.Left)</c>.</remarks>
		BT2020_Limited = 0x21102609u,

		/// <summary>Equivalent to <c>Equivalent to DXGI_COLOR_SPACE_YCBCR_FULL_G22_LEFT_P2020</c>.</summary>
		/// <remarks>Defined as: <c>DefineColorspace(ColorType.YCbCr, ColorRange.Full, ColorPrimaries.BT2020, TransferCharacteristics.PQ, MatrixCoefficients.BT2020_NCL, ChromaLocation.Left)</c>.</remarks>
		BT2020_Full = 0x22102609u,

		/// <summary>The default colorspace for RGB surfaces if no colorspace is specified.</summary>
		RGB_Default = SRGB,

		/// <summary>The default colorspace for YUV surfaces if no colorspace is specified.</summary>
		YUV_Default = BT601_Limited,
	}
	#endregion
}

/// <summary>
/// Contains the various extensions related to the <see cref="SDL.Colorspace"/>.
/// </summary>
public static class ColorspaceExtensions
{
	extension(SDL.Colorspace colorspace)
	{
		#region Properties
		/// <summary>Gets the color type of the given colorspace.</summary>
		public SDL.ColorType ColorType => SDL.GetColorType(colorspace);

		/// <summary>Gets the transfer characteristics of the given colorspace.</summary>
		public SDL.TransferCharacteristics TransferCharacteristics => SDL.GetTransferCharacteristics(colorspace);

		/// <summary>Gets the color range of the given colorspace.</summary>
		public SDL.ColorRange ColorRange => SDL.GetColorRange(colorspace);

		/// <summary>Gets the color primaries of the given colorspace.</summary>
		public SDL.ColorPrimaries ColorPrimaries => SDL.GetColorPrimaries(colorspace);

		/// <summary>Gets the matrix coefficients of the given colorspace.</summary>
		public SDL.MatrixCoefficients MatrixCoefficients => SDL.GetMatrixCoefficients(colorspace);

		/// <summary>Gets the chroma location of the given colorspace.</summary>
		public SDL.ChromaLocation ChromaLocation => SDL.GetChromaLocation(colorspace);

		/// <summary>Whether the colorspace uses an <see cref="SDL.ColorRange.Full"/> range.</summary>
		public bool IsFullRange => SDL.IsColorspaceFullRange(colorspace);

		/// <summary>Whether the colorspace uses an <see cref="SDL.ColorRange.Limited"/> range.</summary>
		public bool IsLimitedRange => SDL.IsColorspaceLimitedRange(colorspace);

		/// <summary>Whether the colorspaces uses the <see cref="SDL.MatrixCoefficients.BT2020_NCL"/> matrix coefficients.</summary>
		public bool UsesMatrixBT2020_NCL => SDL.IsColorspaceMatrixBT2020_NCL(colorspace);

		/// <summary>
		/// Whether the colorspaces uses the <see cref="SDL.MatrixCoefficients.BT601"/>
		/// (or the <see cref="SDL.MatrixCoefficients.BT470BG"/>) matrix coefficients.
		/// </summary>
		public bool UsesMatrixBT601 => SDL.IsColorspaceMatrixBT601(colorspace);

		/// <summary>Whether the colorspaces uses the <see cref="SDL.MatrixCoefficients.BT709"/> matrix coefficients.</summary>
		public bool UsesMatrixBT709 => SDL.IsColorspaceMatrixBT709(colorspace);
		#endregion
	}
}
