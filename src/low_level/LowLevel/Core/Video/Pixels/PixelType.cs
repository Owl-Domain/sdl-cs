namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the pixel type.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_PixelType</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PixelType"/>.
	/// </remarks>
	public enum PixelType : uint
	{
		/// <summary>The pixel type is unknown.</summary>
		Unknown,

		/// <summary>The pixel is indexed into a 1 bit palette, which allows for 2 possible colors.</summary>
		/// <remarks>This is available since SDL 3.2.0 as <c>SDL_PIXELTYPE_INDEX1</c>.</remarks>
		Index1,

		/// <summary>The pixel is indexed into a 4 bit palette, which allows for 16 possible colors.</summary>
		/// <remarks>This is available since SDL 3.2.0 as <c>SDL_PIXELTYPE_INDEX4</c>.</remarks>
		Index4,

		/// <summary>The pixel is indexed into an 8 bit palette, which allows for 256 possible colors.</summary>
		/// <remarks>This is available since SDL 3.2.0 as <c>SDL_PIXELTYPE_INDEX8</c>.</remarks>
		Index8,

		/// <summary>The pixel data is packed into 8 bits, aka 1 byte.</summary>
		Packed8,

		/// <summary>The pixel data is packed into 16 bits, aka 2 bytes.</summary>
		Packed16,

		/// <summary>The pixel data is packed into 32 bits, aka 4 bytes.</summary>
		Packed32,

		/// <summary>The pixel data is packed into an array of <see cref="byte"/> values per channel.</summary>
		ArrayU8,

		/// <summary>The pixel data is packed into an array of <see cref="ushort"/> values per channel.</summary>
		ArrayU16,

		/// <summary>The pixel data is packed into an array of <see cref="uint"/> values per channel.</summary>
		ArrayU32,

		/// <summary>The pixel data is packed into an array of <see cref="Half"/> values per channel.</summary>
		ArrayF16,

		/// <summary>The pixel data is packed into an array of <see cref="float"/> values per channel.</summary>
		ArrayF32,

		/// <summary>The pixel is indexed into a 2 bit palette, which allows for 4 possible colors.</summary>
		/// <remarks>
		/// This is available since SDL 3.2.0 as <c>SDL_PIXELTYPE_INDEX2</c>.<br/>
		/// <br/>
		/// This has been appended onto the end for <see href="https://github.com/libsdl-org/sdl2-compat">sdl2-compat</see> compatibility.
		/// </remarks>
		Index2,
	}
	#endregion
}
