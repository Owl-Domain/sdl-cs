namespace OwlDomain.SDL3;

partial class SDL
{
	#region Define pixel format functions
	/// <summary>Defines a custom, non-fourCC pixel formats.</summary>
	/// <param name="type">The type of the new format.</param>
	/// <param name="order">The order of the new format.</param>
	/// <param name="layout">The layout of the new format.</param>
	/// <param name="bits">The number of bits per pixel of the new format.</param>
	/// <param name="bytes">The number of bytes per pixel of the new format.</param>
	/// <returns>A custom <see cref="PixelFormat"/> value created from the given parameters.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_DEFINE_PIXELFORMAT</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DEFINE_PIXELFORMAT"/>.
	/// </remarks>
	private static PixelFormat DefinePixelFormat(uint type, uint order, uint layout, uint bits, uint bytes)
	{
		uint value =
			(1 << 28) |
			(type << 24) |
			(order << 20) |
			(layout << 16) |
			(bits << 8) |
			bytes
		;

		return (PixelFormat)value;
	}

	/// <inheritdoc cref="DefinePixelFormat(uint, uint, uint, uint, uint)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PixelFormat DefinePixelFormat(PixelType type, BitmapOrder order, PackedLayout layout, int bits, int bytes)
	{
		return DefinePixelFormat((uint)type, (uint)order, (uint)layout, (uint)bits, (uint)bytes);
	}

	/// <inheritdoc cref="DefinePixelFormat(uint, uint, uint, uint, uint)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PixelFormat DefinePixelFormat(PixelType type, PackedOrder order, PackedLayout layout, int bits, int bytes)
	{
		return DefinePixelFormat((uint)type, (uint)order, (uint)layout, (uint)bits, (uint)bytes);
	}

	/// <inheritdoc cref="DefinePixelFormat(uint, uint, uint, uint, uint)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PixelFormat DefinePixelFormat(PixelType type, ArrayOrder order, PackedLayout layout, int bits, int bytes)
	{
		return DefinePixelFormat((uint)type, (uint)order, (uint)layout, (uint)bits, (uint)bytes);
	}

	/// <summary>Defines a custom FourCC pixel format.</summary>
	/// <param name="a">The first character of the fourCC code.</param>
	/// <param name="b">The second character of the fourCC code.</param>
	/// <param name="c">The third character of the fourCC code.</param>
	/// <param name="d">The fourth character of the fourCC code.</param>
	/// <returns>A FourCC <see cref="PixelFormat"/> value created from the given parameters.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_DEFINE_PIXELFOURCC</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DEFINE_PIXELFOURCC"/>.
	/// </remarks>
	public static PixelFormat DefinePixelFourCC(char a, char b, char c, char d)
	{
		uint value =
			(((uint)(byte)a) << 0) |
			(((uint)(byte)b) << 8) |
			(((uint)(byte)c) << 16) |
			(((uint)(byte)d) << 24);
		;

		return (PixelFormat)value;
	}

	/// <summary>Defines a custom FourCC pixel format.</summary>
	/// <param name="fourCC">A <see cref="string"/> of 4 characters representing the FourCC value.</param>
	/// <returns>A FourCC <see cref="PixelFormat"/> value created from the given parameters.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_DEFINE_PIXELFOURCC</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DEFINE_PIXELFOURCC"/>.
	/// </remarks>
	public static PixelFormat DefinePixelFourCC(string fourCC) => DefinePixelFourCC(fourCC[0], fourCC[1], fourCC[2], fourCC[3]);
	#endregion

	#region Get pixel format component functions
	/// <summary>Gets the pixel layout of the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the pixel layout for.</param>
	/// <returns>The pixel layout of the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELLAYOUT</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELLAYOUT"/>.
	/// </remarks>
	public static PackedLayout GetPixelLayout(PixelFormat format) => (PackedLayout)((((uint)format) >> 16) & 0x0f);

	/// <summary>Gets the pixel type of the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the pixel type for.</param>
	/// <returns>The pixel type of the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELTYPE</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELTYPE"/>.
	/// </remarks>
	public static PixelType GetPixelType(PixelFormat format) => (PixelType)((((uint)format) >> 24) & 0x0f);

	/// <summary>Gets the pixel order of the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the pixel order for.</param>
	/// <returns>The pixel order of the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// The returned value will likely be one of the <see cref="PackedOrder"/>, <see cref="ArrayOrder"/> or <see cref="BitmapOrder"/>.<br/>
	/// You can also use <see cref="GetPackedOrder(PixelFormat)"/>, <see cref="GetArrayOrder(PixelFormat)"/>
	/// or <see cref="GetBitmapOrder(PixelFormat)"/> if you know which order type you need.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELORDER</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELORDER"/>.
	/// </remarks>
	public static uint GetPixelOrder(PixelFormat format) => (((uint)format) >> 24) & 0x0f;

	/// <summary>Gets the pixel <see cref="PackedOrder"/> of the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the pixel order for.</param>
	/// <returns>The pixel order of the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELORDER</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELORDER"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PackedOrder GetPackedOrder(PixelFormat format) => (PackedOrder)GetPixelOrder(format);

	/// <summary>Gets the pixel <see cref="BitmapOrder"/> of the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the pixel order for.</param>
	/// <returns>The pixel order of the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELORDER</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELORDER"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static BitmapOrder GetBitmapOrder(PixelFormat format) => (BitmapOrder)GetPixelOrder(format);

	/// <summary>Gets the pixel <see cref="ArrayOrder"/> of the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the pixel order for.</param>
	/// <returns>The pixel order of the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELORDER</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELORDER"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ArrayOrder GetArrayOrder(PixelFormat format) => (ArrayOrder)GetPixelOrder(format);

	/// <summary>Gets the amount of bits used per pixel in the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get bits per pixel value for.</param>
	/// <returns>The amount of bits used per pixel in the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_BITSPERPIXEL</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_BITSPERPIXEL"/>.
	/// </remarks>
	public static int GetBitsPerPixel(PixelFormat format) => IsPixelFormatFourCC(format) ? 0 : (int)((((uint)format) >> 8) & 0xff);

	/// <summary>Gets the amount of bytes used per pixel in the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get bytes per pixel value for.</param>
	/// <returns>The amount of bytes used per pixel in the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_BYTESPERPIXEL</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_BYTESPERPIXEL"/>.
	/// </remarks>
	public static int GetBytesPerPixel(PixelFormat format)
	{
		if (IsPixelFormatFourCC(format))
		{
			return format switch
			{
				PixelFormat.YUY2 or
				PixelFormat.UYVY or
				PixelFormat.YVYU or
				PixelFormat.P010 or
				PixelFormat.I0FL or
				PixelFormat.I4FL => 2,

				_ => 1,
			};
		}

		return (int)((((uint)format) >> 0) & 0xff);
	}
	#endregion

	#region Get pixel format flag functions
	/// <summary>Gets the flags for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the flags for.</param>
	/// <returns>The flags for the given pixel <paramref name="format"/>.</returns>
	/// <remarks>
	/// This function is generally not needed directly by an app, and instead more specific
	/// checks like <see cref="IsPixelFormatFourCC(PixelFormat)"/> should be used.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_PIXELFLAG</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PIXELFLAG"/>.
	/// </remarks>
	public static uint GetPixelFlags(PixelFormat format) => (((uint)format) >> 28) & 0x0f;

	/// <summary>Checks whether the given pixel <paramref name="format"/> is a FourCC format.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> is a FourCC format, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_FOURCC</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_FOURCC"/>.
	/// </remarks>
	public static bool IsPixelFormatFourCC(PixelFormat format) => format != default && (GetPixelFlags(format) is not 1);

	/// <summary>Checks whether the given pixel <paramref name="format"/> is an indexed format.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> is an indexed format, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_INDEXED</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_INDEXED"/>.
	/// </remarks>
	public static bool IsPixelFormatIndexed(PixelFormat format)
	{
		if (IsPixelFormatFourCC(format))
			return false;

		return format.Type switch
		{
			PixelType.Index1 or
			PixelType.Index2 or
			PixelType.Index4 or
			PixelType.Index8 => true,

			_ => false,
		};
	}

	/// <summary>Checks whether the given pixel <paramref name="format"/> is a packed format.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> is a packed format, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_PACKED</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_PACKED"/>.
	/// </remarks>
	public static bool IsPixelFormatPacked(PixelFormat format)
	{
		if (IsPixelFormatFourCC(format))
			return false;

		return format.Type switch
		{
			PixelType.Packed8 or
			PixelType.Packed16 or
			PixelType.Packed32 => true,

			_ => false,
		};
	}

	/// <summary>Checks whether the given pixel <paramref name="format"/> is an array format.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> is an array format, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_ARRAY</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_ARRAY"/>.
	/// </remarks>
	public static bool IsPixelFormatArray(PixelFormat format)
	{
		if (IsPixelFormatFourCC(format))
			return false;

		return format.Type switch
		{
			PixelType.ArrayU8 or
			PixelType.ArrayU16 or
			PixelType.ArrayU32 or
			PixelType.ArrayF16 or
			PixelType.ArrayF32 => true,

			_ => false,
		};
	}

	/// <summary>Checks whether the given pixel <paramref name="format"/> is a floating point format.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> is a floating point format, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_FLOAT</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_FLOAT"/>.
	/// </remarks>
	public static bool IsPixelFormatFloat(PixelFormat format)
	{
		if (IsPixelFormatFourCC(format))
			return false;

		return format.Type switch
		{
			PixelType.ArrayF16 or
			PixelType.ArrayF32 => true,

			_ => false,
		};
	}

	/// <summary>Checks whether the given pixel <paramref name="format"/> has an alpha channel.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> has an alpha channel, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_ALPHA</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_ALPHA"/>.
	/// </remarks>
	public static bool IsPixelFormatAlpha(PixelFormat format)
	{
		if (IsPixelFormatPacked(format))
		{
			return format.PackedOrder switch
			{
				PackedOrder.ARGB or
				PackedOrder.RGBA or
				PackedOrder.ABGR or
				PackedOrder.BGRA => true,

				_ => false,
			};
		}

		if (IsPixelFormatAlpha(format))
		{
			return format.ArrayOrder switch
			{
				ArrayOrder.ARGB or
				ArrayOrder.RGBA or
				ArrayOrder.ABGR or
				ArrayOrder.BGRA => true,

				_ => false,
			};
		}

		return false;
	}

	/// <summary>Checks whether the given pixel <paramref name="format"/> is a 10-bit format.</summary>
	/// <param name="format">The pixel format to check.</param>
	/// <returns><see langword="true"/> if the given pixel <paramref name="format"/> is a 10-bit format, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as a macro named <c>SDL_ISPIXELFORMAT_10BIT</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ISPIXELFORMAT_10BIT"/>.
	/// </remarks>
	public static bool IsPixelFormat10Bit(PixelFormat format)
	{
		if (IsPixelFormatFourCC(format))
			return false;

		return
			format.Type is PixelType.Packed32 &&
			format.Layout is PackedLayout.Layout2101010
		;
	}
	#endregion

	#region Functions
	/// <summary>Gets the human readable name for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the human readable name for.</param>
	/// <returns>
	/// The human readable name for the given pixel <paramref name="format"/>,
	/// or <c>"SDL_PIXELFORMAT_UNKNOWN"</c> if the format isn't recognized.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetPixelFormatName</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetPixelFormatName"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetPixelFormatName")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetPixelFormatName(PixelFormat format);

	/// <summary>Gets the human readable name for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the human readable name for.</param>
	/// <returns>
	/// The human readable name for the given pixel <paramref name="format"/>, 
	/// or <see langword="null"/> if the format isn't recognized.
	/// </returns>
	/// <remarks>
	/// This is a helper function that wraps <see cref="GetPixelFormatName(PixelFormat)"/> to have a nicer return value.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetPixelFormatName"/>.
	/// </remarks>
	public static string? GetPixelFormatNameOrNull(PixelFormat format)
	{
		String value = GetPixelFormatName(format);
		string? str = value.AsString;

		return str is "SDL_PIXELFORMAT_UNKNOWN" ? null : str;
	}

	/// <summary>Converts a <paramref name="bitsPerPixel"/> value and the RGBA masks to an enumerated <see cref="PixelFormat"/>.</summary>
	/// <param name="bitsPerPixel">The amount of bits per pixel, usually <c>15</c>, <c>16</c>, or <c>32</c>.</param>
	/// <param name="redMask">The red mask for the format.</param>
	/// <param name="greenMask">The green mask for the format.</param>
	/// <param name="blueMask">The blue mask for the format.</param>
	/// <param name="alphaMask">The alpha mask for the format.</param>
	/// <returns>
	/// The <see cref="PixelFormat"/> value corresponding to the format 
	/// masks, or <see cref="PixelFormat.Unknown"/> if there's no match.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetPixelFormatForMasks</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetPixelFormatForMasks"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetPixelFormatForMasks")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial PixelFormat GetPixelFormatForMasks(int bitsPerPixel, uint redMask, uint greenMask, uint blueMask, uint alphaMask);

	/// <summary>Gets the details for the given pixel <paramref name="format"/>.</summary>
	/// <param name="format">The pixel format to get the details for.</param>
	/// <returns>
	/// The details about the given pixel <paramref name="format"/>, or <see langword="null"/> 
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetPixelFormatDetails</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetPixelFormatDetails"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetPixelFormatDetails")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial PixelFormatDetails GetPixelFormatDetails(PixelFormat format);
	#endregion
}
