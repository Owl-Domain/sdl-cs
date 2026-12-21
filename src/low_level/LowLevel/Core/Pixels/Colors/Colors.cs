namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Palette functions
	/// <summary>Creates a new palette structure with the specified <paramref name="amount"/> of color entries.</summary>
	/// <param name="amount">The amount of color entries in the new palette.</param>
	/// <returns>Returns a new <see cref="Palette"/> on success, or <see langword="null"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The palette entries are initialized to white.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreatePalette</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreatePalette"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreatePalette")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Palette CreatePalette(int amount);

	/// <summary>Frees a <paramref name="palette"/> created with <see cref="CreatePalette(int)"/>.</summary>
	/// <param name="palette">The <see cref="Palette"/> to free.</param>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_DestroyPalette</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DestroyPalette"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyPalette")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyPalette(Palette palette);

	/// <summary>Sets a range of <paramref name="colors"/> in the given <paramref name="palette"/>.</summary>
	/// <param name="palette">The palette to modify.</param>
	/// <param name="colors">The colors to copy into the given <paramref name="palette"/>.</param>
	/// <param name="index">The index of the first <paramref name="palette"/> entry to modify.</param>
	/// <param name="amount">The amount of entries to modify.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If <paramref name="amount"/> is larger than the size of the given <paramref name="palette"/> minus the <paramref name="index"/>, then the
	/// <paramref name="amount"/> is truncated to the amount that will fit into the <paramref name="palette"/> starting from the given <paramref name="index"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetPaletteColors</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetPaletteColors"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetPaletteColors")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetPaletteColors(Palette palette, Color* colors, int index, int amount);

	/// <summary>Sets a range of <paramref name="colors"/> in the given <paramref name="palette"/>.</summary>
	/// <param name="palette">The palette to modify.</param>
	/// <param name="colors">The colors to copy into the given <paramref name="palette"/>.</param>
	/// <param name="index">The index of the first <paramref name="palette"/> entry to modify.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If <paramref name="colors"/> span is larger than the size of the given <paramref name="palette"/> minus the <paramref name="index"/>, then the
	/// <paramref name="colors"/> span is truncated to the amount that will fit into the <paramref name="palette"/> starting from the given <paramref name="index"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetPaletteColors</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetPaletteColors"/>.
	/// </remarks>
	public static bool SetPaletteColors(Palette palette, ReadOnlySpan<Color> colors, int index)
	{
		fixed (Color* pointer = colors)
			return SetPaletteColors(palette, pointer, index, colors.Length);
	}

	/// <summary>Sets a range of <paramref name="colors"/> in the given <paramref name="palette"/>.</summary>
	/// <param name="palette">The palette to modify.</param>
	/// <param name="index">The index of the first <paramref name="palette"/> entry to modify.</param>
	/// <param name="colors">The colors to copy into the given <paramref name="palette"/>.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If <paramref name="colors"/> span is larger than the size of the given <paramref name="palette"/> minus the <paramref name="index"/>, then the
	/// <paramref name="colors"/> span is truncated to the amount that will fit into the <paramref name="palette"/> starting from the given <paramref name="index"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetPaletteColors</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetPaletteColors"/>.
	/// </remarks>
	public static bool SetPaletteColors(Palette palette, int index, params ReadOnlySpan<Color> colors)
	{
		fixed (Color* pointer = colors)
			return SetPaletteColors(palette, pointer, index, colors.Length);
	}
	#endregion

	#region Get RGB(A) functions
	/// <summary>Gets the RGB values from a pixel in the specified <paramref name="format"/>.</summary>
	/// <param name="pixelValue">The pixel value to get the RGB values for.</param>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <param name="red">The red chanel value.</param>
	/// <param name="green">The green channel value.</param>
	/// <param name="blue">The blue channel value.</param>
	/// <remarks>
	/// This function uses the entire 8-bit <c>[0..255]</c> range when converting color components from pixel formats
	/// with less than 8-bits per RGB component, e.g. a completely white pixel in a 16-bit <see cref="PixelFormat.RGB565"/>
	/// format would return <c>[0xff, 0xff, 0xff]</c> and not <c>[0xf8, 0xfc, 0xf8]</c>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRGB</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRGB"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRGB")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void GetRGB(uint pixelValue, PixelFormatDetails format, Palette palette, out byte red, out byte green, out byte blue);

	/// <summary>Gets the RGB values from a pixel in the specified <paramref name="format"/>.</summary>
	/// <param name="pixelValue">The pixel value to get the RGB values for.</param>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <param name="red">The red chanel value.</param>
	/// <param name="green">The green channel value.</param>
	/// <param name="blue">The blue channel value.</param>
	/// <param name="alpha">The alpha channel value.</param>
	/// <remarks>
	/// This function uses the entire 8-bit <c>[0..255]</c> range when converting color components from pixel formats
	/// with less than 8-bits per RGB component, e.g. a completely white pixel in a 16-bit <see cref="PixelFormat.RGB565"/>
	/// format would return <c>[0xff, 0xff, 0xff]</c> and not <c>[0xf8, 0xfc, 0xf8]</c>.<br/>
	/// <br/>
	/// If the <paramref name="format"/> has no <paramref name="alpha"/> component, then the
	/// <paramref name="alpha"/> value will be returned as <c>0xff</c> (fully opaque).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRGBA</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRGBA"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRGBA")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void GetRGBA(uint pixelValue, PixelFormatDetails format, Palette palette, out byte red, out byte green, out byte blue, out byte alpha);

	/// <inheritdoc cref="GetRGBA(uint, PixelFormatDetails, Palette, out byte, out byte, out byte, out byte)"/>
	public static void GetRGB(uint pixelValue, PixelFormatDetails format, Palette palette, out byte red, out byte green, out byte blue, out byte alpha)
	{
		GetRGBA(pixelValue, format, palette, out red, out green, out blue, out alpha);
	}

	/// <summary>Gets the RGBA <paramref name="color"/> from a pixel in the specified <paramref name="format"/>.</summary>
	/// <param name="pixelValue">The pixel value to get the RGB values for.</param>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <param name="color">The color value with all of the channel values filled.</param>
	/// <remarks>
	/// This function uses the entire 8-bit <c>[0..255]</c> range when converting color components from pixel formats
	/// with less than 8-bits per RGB component, e.g. a completely white pixel in a 16-bit <see cref="PixelFormat.RGB565"/>
	/// format would return <c>[0xff, 0xff, 0xff]</c> and not <c>[0xf8, 0xfc, 0xf8]</c>.<br/>
	/// <br/>
	/// If the <paramref name="format"/> has no alpha component, then the
	/// alpha value will be returned as <c>0xff</c> (fully opaque).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRGBA</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRGBA"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GetRGB(uint pixelValue, PixelFormatDetails format, Palette palette, out Color color)
	{
		GetRGBA(pixelValue, format, palette, out byte red, out byte green, out byte blue, out byte alpha);
		color = new(red, green, blue, alpha);
	}

	/// <summary>Gets the RGBA color from a pixel in the specified <paramref name="format"/>.</summary>
	/// <param name="pixelValue">The pixel value to get the RGB values for.</param>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <returns>The color value with all of the channel values filled.</returns>
	/// <remarks>
	/// This function uses the entire 8-bit <c>[0..255]</c> range when converting color components from pixel formats
	/// with less than 8-bits per RGB component, e.g. a completely white pixel in a 16-bit <see cref="PixelFormat.RGB565"/>
	/// format would return <c>[0xff, 0xff, 0xff]</c> and not <c>[0xf8, 0xfc, 0xf8]</c>.<br/>
	/// <br/>
	/// If the <paramref name="format"/> has no alpha component, then the
	/// alpha value will be returned as <c>0xff</c> (fully opaque).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRGBA</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRGBA"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Color GetRGB(uint pixelValue, PixelFormatDetails format, Palette palette)
	{
		GetRGB(pixelValue, format, palette, out Color color);
		return color;
	}

	/// <inheritdoc cref="GetRGB(uint, PixelFormatDetails, Palette, out Color)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GetRGB(uint pixelValue, PixelFormatDetails format, Palette palette, out FColor color)
	{
		GetRGB(pixelValue, format, palette, out Color rgb);
		color = rgb.ToFColor;
	}

	/// <inheritdoc cref="GetRGBA(uint, PixelFormatDetails, Palette, out byte, out byte, out byte, out byte)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GetRGBA(uint pixelValue, PixelFormatDetails format, Palette palette, out float red, out float green, out float blue, out float alpha)
	{
		GetRGB(pixelValue, format, palette, out FColor color);

		red = color.Red;
		green = color.Green;
		blue = color.Blue;
		alpha = color.Alpha;
	}

	/// <inheritdoc cref="GetRGB(uint, PixelFormatDetails, Palette, out byte, out byte, out byte)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GetRGB(uint pixelValue, PixelFormatDetails format, Palette palette, out float red, out float green, out float blue)
	{
		GetRGB(pixelValue, format, palette, out FColor color);

		red = color.Red;
		green = color.Green;
		blue = color.Blue;
	}
	#endregion

	#region Map RGB(A) functions
	/// <summary>Maps an RGB triple to an opaque pixel value for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <param name="red">The red channel value.</param>
	/// <param name="green">The green channel value.</param>
	/// <param name="blue">The blue channel value.</param>
	/// <returns>The pixel value in the given <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function maps the RGB color value to the specified pixel format and returns the pixel
	/// value best approximating the given RGB color value for the given pixel format.<br/>
	/// <br/>
	/// If the format has a palette (8-bit) the index of the closest matching color in the palette will be returned.<br/>
	/// <br/>
	/// If the specified pixel format has an alpha component it will be returned as all 1 bits (fully opaque).<br/>
	/// <br/>
	/// If the pixel format's bits-per-pixel (color depth) is less than 32 bits-per-pixel then the unused upper bits of the returned value can safely be ignored
	/// (e.g., with 16 bits-per-pixel formats the returned value can be assigned to a <see langword="ushort"/> and similarly a <see langword="byte"/> for 8 bits-per-pixel formats).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_MapRGB</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MapRGB"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_MapRGB")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial uint MapRGB(PixelFormatDetails format, Palette palette, byte red, byte green, byte blue);

	/// <summary>Maps an RGBA quadruple to a pixel value for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <param name="red">The red channel value.</param>
	/// <param name="green">The green channel value.</param>
	/// <param name="blue">The blue channel value.</param>
	/// <param name="alpha">The alpha channel value.</param>
	/// <returns>The pixel value in the given <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function maps the RGBA color value to the specified pixel format and returns the pixel
	/// value best approximating the given RGBA color value for the given pixel format.<br/>
	/// <br/>
	/// If the format has a palette (8-bit) the index of the closest matching color in the palette will be returned.<br/>
	/// <br/>
	/// If the specified pixel format has an alpha component it will be returned as all 1 bits (fully opaque).<br/>
	/// <br/>
	/// If the pixel format's bits-per-pixel (color depth) is less than 32 bits-per-pixel then the unused upper bits of the returned value can safely be ignored
	/// (e.g., with 16 bits-per-pixel formats the returned value can be assigned to a <see langword="ushort"/> and similarly a <see langword="byte"/> for 8 bits-per-pixel formats).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_MapRGBA</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MapRGBA"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_MapRGBA")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial uint MapRGBA(PixelFormatDetails format, Palette palette, byte red, byte green, byte blue, byte alpha);

	/// <inheritdoc cref="MapRGBA(PixelFormatDetails, Palette, byte, byte, byte, byte)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MapRGB(PixelFormatDetails format, Palette palette, byte red, byte green, byte blue, byte alpha)
	{
		return MapRGBA(format, palette, red, green, blue, alpha);
	}

	/// <summary>Maps an RGBA color to a pixel value for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format.</param>
	/// <param name="palette">An optional palette for indexed formats.</param>
	/// <param name="color">The color to map.</param>
	/// <returns>The pixel value in the given <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function maps the RGBA color value to the specified pixel format and returns the pixel
	/// value best approximating the given RGB color value for the given pixel format.<br/>
	/// <br/>
	/// If the format has a palette (8-bit) the index of the closest matching color in the palette will be returned.<br/>
	/// <br/>
	/// If the specified pixel format has an alpha component it will be returned as all 1 bits (fully opaque).<br/>
	/// <br/>
	/// If the pixel format's bits-per-pixel (color depth) is less than 32 bits-per-pixel then the unused upper bits of the returned value can safely be ignored
	/// (e.g., with 16 bits-per-pixel formats the returned value can be assigned to a <see langword="ushort"/> and similarly a <see langword="byte"/> for 8 bits-per-pixel formats).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_MapRGBA</c>, and it is thread-safe,
	/// as long as a different thread doesn't modify or destroy the given <paramref name="palette"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MapRGBA"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MapRGB(PixelFormatDetails format, Palette palette, Color color)
	{
		return MapRGB(format, palette, color.Red, color.Green, color.Blue, color.Alpha);
	}

	/// <inheritdoc cref="MapRGB(PixelFormatDetails, Palette, Color)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MapRGB(PixelFormatDetails format, Palette palette, FColor color) => MapRGB(format, palette, color.ToColor);
	#endregion

	#region Map RGB(A) functions
	/// <summary>Maps an RGB triple to an opaque pixel value for the given <paramref name="surface"/>.</summary>
	/// <param name="surface">The surface to use to derive the pixel format and palette.</param>
	/// <param name="red">The red channel value.</param>
	/// <param name="green">The green channel value.</param>
	/// <param name="blue">The blue channel value.</param>
	/// <returns>The pixel value in the format of the given <paramref name="surface"/>.</returns>
	/// <remarks>
	/// This function maps the RGB color value to the specified pixel format and returns the pixel
	/// value best approximating the given RGB color value for the given pixel format.<br/>
	/// <br/>
	/// If the surface has a palette (8-bit) the index of the closest matching color in the palette will be returned.<br/>
	/// <br/>
	/// If the surface pixel format has an alpha component it will be returned as all 1 bits (fully opaque).<br/>
	/// <br/>
	/// If the pixel format's bits-per-pixel (color depth) is less than 32 bits-per-pixel then the unused upper bits of the returned value can safely be ignored
	/// (e.g., with 16 bits-per-pixel formats the returned value can be assigned to a <see langword="ushort"/> and similarly a <see langword="byte"/> for 8 bits-per-pixel formats).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_MapSurfaceRGB</c>, and it can be called on different threads with different <paramref name="surface"/> values.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MapSurfaceRGB"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_MapSurfaceRGB")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial uint MapSurfaceRGB(Surface surface, byte red, byte green, byte blue);

	/// <summary>Maps an RGBA quadruple to a pixel value for the given <paramref name="surface"/>.</summary>
	/// <param name="surface">The surface to use to derive the pixel format and palette.</param>
	/// <param name="red">The red channel value.</param>
	/// <param name="green">The green channel value.</param>
	/// <param name="blue">The blue channel value.</param>
	/// <param name="alpha">The alpha channel value.</param>
	/// <returns>The pixel value in the format of the given <paramref name="surface"/>.</returns>
	/// <remarks>
	/// This function maps the RGB color value to the specified pixel format and returns the pixel
	/// value best approximating the given RGB color value for the given pixel format.<br/>
	/// <br/>
	/// If the surface has a palette (8-bit) the index of the closest matching color in the palette will be returned.<br/>
	/// <br/>
	/// If the surface pixel format has an alpha component it will be returned as all 1 bits (fully opaque).<br/>
	/// <br/>
	/// If the pixel format's bits-per-pixel (color depth) is less than 32 bits-per-pixel then the unused upper bits of the returned value can safely be ignored
	/// (e.g., with 16 bits-per-pixel formats the returned value can be assigned to a <see langword="ushort"/> and similarly a <see langword="byte"/> for 8 bits-per-pixel formats).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_MapSurfaceRGBA</c>, and it can be called on different threads with different <paramref name="surface"/> values.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MapSurfaceRGBA"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_MapSurfaceRGBA")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial uint MapSurfaceRGBA(Surface surface, byte red, byte green, byte blue, byte alpha);

	/// <inheritdoc cref="MapSurfaceRGBA(Surface, byte, byte, byte, byte)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MapSurfaceRGB(Surface surface, byte red, byte green, byte blue, byte alpha)
	{
		return MapSurfaceRGBA(surface, red, green, blue, alpha);
	}

	/// <summary>Maps an RGBA <paramref name="color"/> to a pixel value for the given <paramref name="surface"/>.</summary>
	/// <param name="surface">The surface to use to derive the pixel format and palette.</param>
	/// <param name="color">The color value to map.</param>
	/// <returns>The pixel value in the format of the given <paramref name="surface"/>.</returns>
	/// <remarks>
	/// This function maps the RGB color value to the specified pixel format and returns the pixel
	/// value best approximating the given RGB color value for the given pixel format.<br/>
	/// <br/>
	/// If the surface has a palette (8-bit) the index of the closest matching color in the palette will be returned.<br/>
	/// <br/>
	/// If the surface pixel format has an alpha component it will be returned as all 1 bits (fully opaque).<br/>
	/// <br/>
	/// If the pixel format's bits-per-pixel (color depth) is less than 32 bits-per-pixel then the unused upper bits of the returned value can safely be ignored
	/// (e.g., with 16 bits-per-pixel formats the returned value can be assigned to a <see langword="ushort"/> and similarly a <see langword="byte"/> for 8 bits-per-pixel formats).<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_MapSurfaceRGBA</c>, and it can be called on different threads with different <paramref name="surface"/> values.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_MapSurfaceRGBA"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MapSurfaceRGB(Surface surface, Color color) => MapSurfaceRGB(surface, color.Red, color.Green, color.Blue, color.Alpha);

	/// <inheritdoc cref="MapSurfaceRGB(Surface, Color)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint MapSurfaceRGB(Surface surface, FColor color) => MapSurfaceRGB(surface, color.ToColor);
	#endregion
}
