namespace OwlDomain.SDL3;

partial class SDL
{
	#region Define colorspace functions
	/// <summary>Defines a custom <see cref="Colorspace"/>.</summary>
	/// <param name="type">The type of the new colorspace.</param>
	/// <param name="range">The range of the new colorspace.</param>
	/// <param name="primaries">The primaries of the new colorspace.</param>
	/// <param name="transfer">The transfer characteristics of the new colorspace.</param>
	/// <param name="matrix">The matrix coefficients of the new colorspace.</param>
	/// <param name="chroma">The chrome sample location of the new colorspace.</param>
	/// <returns>A custom <see cref="Colorspace"/> value create from the given parameters.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_DEFINE_COLORSPACE</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DEFINE_COLORSPACE"/>.
	/// </remarks>
	public static Colorspace DefineColorspace(
		ColorType type,
		ColorRange range,
		ColorPrimaries primaries,
		TransferCharacteristics transfer,
		MatrixCoefficients matrix,
		ChromaLocation chroma)
	{
		uint value =
			(((uint)type) << 28) |
			(((uint)range) << 24) |
			(((uint)chroma) << 20) |
			(((uint)primaries) << 10) |
			(((uint)transfer) << 5) |
			(((uint)matrix) << 0)
		;

		return (Colorspace)value;
	}
	#endregion

	#region Get colorspace component functions
	/// <summary>Gets the color type for the given <paramref name="colorspace"/>.</summary>
	/// <param name="colorspace">The colorspace to get the color type for.</param>
	/// <returns>The color type for the given <paramref name="colorspace"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_COLORSPACETYPE</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_COLORSPACETYPE"/>.
	/// </remarks>
	public static ColorType GetColorType(Colorspace colorspace) => (ColorType)(((uint)colorspace >> 28) & 0x0f);

	/// <summary>Gets the transfer characteristics for the given <paramref name="colorspace"/>.</summary>
	/// <param name="colorspace">The colorspace to get the transfer characteristics for.</param>
	/// <returns>The transfer characteristics for the given <paramref name="colorspace"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_COLORSPACETRANSFER</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_COLORSPACETRANSFER"/>.
	/// </remarks>
	public static TransferCharacteristics GetTransferCharacteristics(Colorspace colorspace) => (TransferCharacteristics)(((uint)colorspace >> 5) & 0x1f);

	/// <summary>Gets the color range for the given <paramref name="colorspace"/>.</summary>
	/// <param name="colorspace">The colorspace to get the color range for.</param>
	/// <returns>The color range for the given <paramref name="colorspace"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_COLORSPACERANGE</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_COLORSPACERANGE"/>.
	/// </remarks>
	public static ColorRange GetColorRange(Colorspace colorspace) => (ColorRange)(((uint)colorspace >> 24) & 0x0f);

	/// <summary>Gets the color primaries for the given <paramref name="colorspace"/>.</summary>
	/// <param name="colorspace">The colorspace to get the color primaries for.</param>
	/// <returns>The color primaries for the given <paramref name="colorspace"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_COLORSPACEPRIMARIES</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_COLORSPACEPRIMARIES"/>.
	/// </remarks>
	public static ColorPrimaries GetColorPrimaries(Colorspace colorspace) => (ColorPrimaries)(((uint)colorspace >> 10) & 0x1f);

	/// <summary>Gets the matrix coefficients for the given <paramref name="colorspace"/>.</summary>
	/// <param name="colorspace">The colorspace to get the matrix coefficients for.</param>
	/// <returns>The matrix coefficients for the given <paramref name="colorspace"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_COLORSPACEMATRIX</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_COLORSPACEMATRIX"/>.
	/// </remarks>
	public static MatrixCoefficients GetMatrixCoefficients(Colorspace colorspace) => (MatrixCoefficients)(((uint)colorspace) & 0x1f);

	/// <summary>Gets the chroma location for the given <paramref name="colorspace"/>.</summary>
	/// <param name="colorspace">The colorspace to get the chroma location for.</param>
	/// <returns>The chroma location for the given <paramref name="colorspace"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_COLORSPACECHROMA</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_COLORSPACECHROMA"/>.
	/// </remarks>
	public static ChromaLocation GetChromaLocation(Colorspace colorspace) => (ChromaLocation)(((uint)colorspace >> 20) & 0x0f);
	#endregion

	#region Colorspace check functions
	/// <summary>Checks whether the given <paramref name="colorspace"/> has a <see cref="ColorRange.Full"/> range.</summary>
	/// <param name="colorspace">The colorspace to check.</param>
	/// <returns><see langword="true"/> if the given <paramref name="colorspace"/> has a <see cref="ColorRange.Full"/> range, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISCOLORSPACE_FULL_RANGE</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISCOLORSPACE_FULL_RANGE"/>.
	/// </remarks>
	public static bool IsColorspaceFullRange(Colorspace colorspace) => GetColorRange(colorspace) is ColorRange.Full;

	/// <summary>Checks whether the given <paramref name="colorspace"/> has a <see cref="ColorRange.Limited"/> range.</summary>
	/// <param name="colorspace">The colorspace to check.</param>
	/// <returns><see langword="true"/> if the given <paramref name="colorspace"/> has a <see cref="ColorRange.Limited"/> range, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISCOLORSPACE_LIMITED_RANGE</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISCOLORSPACE_LIMITED_RANGE"/>.
	/// </remarks>
	public static bool IsColorspaceLimitedRange(Colorspace colorspace) => GetColorRange(colorspace) is not ColorRange.Full;

	/// <summary>Checks whether the given <paramref name="colorspace"/> uses the <see cref="MatrixCoefficients.BT2020_NCL"/> matrix coefficients.</summary>
	/// <param name="colorspace">The colorspace to check.</param>
	/// <returns>
	/// <see langword="true"/> if the given <paramref name="colorspace"/> uses the
	/// <see cref="MatrixCoefficients.BT2020_NCL"/> matrix coefficients, <see langword="false"/> otherwise.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISCOLORSPACE_MATRIX_BT2020_NCL</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISCOLORSPACE_MATRIX_BT2020_NCL"/>.
	/// </remarks>
	public static bool IsColorspaceMatrixBT2020_NCL(Colorspace colorspace) => GetMatrixCoefficients(colorspace) is MatrixCoefficients.BT2020_NCL;

	/// <summary>
	/// Checks whether the given <paramref name="colorspace"/> uses the <see cref="MatrixCoefficients.BT601"/>
	/// (or the <see cref="MatrixCoefficients.BT470BG"/>) matrix coefficients.
	/// </summary>
	/// <param name="colorspace">The colorspace to check.</param>
	/// <returns>
	/// <see langword="true"/> if the given <paramref name="colorspace"/> uses the <see cref="MatrixCoefficients.BT601"/>
	/// (or the <see cref="MatrixCoefficients.BT470BG"/>) matrix coefficients, <see langword="false"/> otherwise.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISCOLORSPACE_MATRIX_BT601</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISCOLORSPACE_MATRIX_BT601"/>.
	/// </remarks>
	public static bool IsColorspaceMatrixBT601(Colorspace colorspace) => GetMatrixCoefficients(colorspace) is MatrixCoefficients.BT601 or MatrixCoefficients.BT470BG;

	/// <summary>Checks whether the given <paramref name="colorspace"/> uses the <see cref="MatrixCoefficients.BT709"/> matrix coefficients.</summary>
	/// <param name="colorspace">The colorspace to check.</param>
	/// <returns>
	/// <see langword="true"/> if the given <paramref name="colorspace"/> uses the
	/// <see cref="MatrixCoefficients.BT709"/> matrix coefficients, <see langword="false"/> otherwise.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISCOLORSPACE_MATRIX_BT709</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISCOLORSPACE_MATRIX_BT709"/>.
	/// </remarks>
	public static bool IsColorspaceMatrixBT709(Colorspace colorspace) => GetMatrixCoefficients(colorspace) is MatrixCoefficients.BT709;
	#endregion
}
