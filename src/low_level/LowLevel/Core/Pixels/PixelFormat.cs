namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the pixel format.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_PixelFormat</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PixelFormat"/>.
	/// </remarks>
	public enum PixelFormat : uint
	{
		/// <summary>The pixel format is unknown.</summary>
		Unknown = 0,

		/// <summary>A <see cref="PixelType.Index1"/> format that stores the first (left-most) pixel in the least significant bits of the byte.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index1, BitmapOrder.HighToLow, 0, 1, 0)</c>.</remarks>
		Index1LSB = 0x11100100u,

		/// <summary>A <see cref="PixelType.Index1"/> format that stores the first (left-most) pixel in the most significant bits of the byte.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index1, BitmapOrder.LowToHigh, 0, 1, 0)</c>.</remarks>
		Index1MSB = 0x11200100u,

		/// <summary>A <see cref="PixelType.Index2"/> format that stores the first (left-most) pixel in the least significant bits of the byte.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index2, BitmapOrder.HighToLow, 0, 2, 0)</c>.</remarks>
		Index2LSB = 0x1c100200u,

		/// <summary>A <see cref="PixelType.Index2"/> format that stores the first (left-most) pixel in the most significant bits of the byte.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index2, BitmapOrder.LowToHigh, 0, 2, 0)</c>.</remarks>
		Index2MSB = 0x1c200200u,

		/// <summary>A <see cref="PixelType.Index4"/> format that stores the first (left-most) pixel in the least significant bits of the byte.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index4, BitmapOrder.HighToLow, 0, 4, 0)</c>.</remarks>
		Index4LSB = 0x12100400u,

		/// <summary>A <see cref="PixelType.Index4"/> format that stores the first (left-most) pixel in the most significant bits of the byte.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index4, BitmapOrder.LowToHigh, 0, 4, 0)</c>.</remarks>
		Index4MSB = 0x12200400u,

		/// <summary>A <see cref="PixelType.Index8"/> format.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Index8, 0, 0, 8, 1)</c>.</remarks>
		Index8 = 0x13000801u,

		/// <summary>
		/// A <see cref="PixelType.Packed8"/> format, that uses the <see cref="PackedOrder.XRGB"/>
		/// ordering and the <see cref="PackedLayout.Layout332"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed8, PackedOrder.XRGB, PackedLayout.Layout332, 8, 1)</c>.</remarks>
		RGB332 = 0x14110801u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.XRGB"/>
		/// ordering and the <see cref="PackedLayout.Layout4444"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.XRGB, PackedLayout.Layout4444, 12, 2)</c>.</remarks>
		XRGB4444 = 0x15120c02u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.XBGR"/>
		/// ordering and the <see cref="PackedLayout.Layout4444"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.XBGR, PackedLayout.Layout4444, 12, 2)</c>.</remarks>
		XBGR4444 = 0x15520c02u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.XRGB"/>
		/// ordering and the <see cref="PackedLayout.Layout1555"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.XRGB, PackedLayout.Layout1555, 15, 2)</c>.</remarks>
		XRGB1555 = 0x15130f02u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.XBGR"/>
		/// ordering and the <see cref="PackedLayout.Layout1555"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.XBGR, PackedLayout.Layout1555, 15, 2)</c>.</remarks>
		XBGR1555 = 0x15530f02u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.ARGB"/>
		/// ordering and the <see cref="PackedLayout.Layout4444"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.ARGB, PackedLayout.Layout4444, 16, 2)</c>.</remarks>
		ARGB4444 = 0x15321002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.RGBA"/>
		/// ordering and the <see cref="PackedLayout.Layout4444"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.RGBA, PackedLayout.Layout4444, 16, 2)</c>.</remarks>
		RGBA4444 = 0x15421002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.ABGR"/>
		/// ordering and the <see cref="PackedLayout.Layout4444"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.ABGR, PackedLayout.Layout4444, 16, 2)</c>.</remarks>
		ABGR4444 = 0x15721002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.BGRA"/>
		/// ordering and the <see cref="PackedLayout.Layout4444"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.BGRA, PackedLayout.Layout4444, 16, 2)</c>.</remarks>
		BGRA4444 = 0x15821002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.ARGB"/>
		/// ordering and the <see cref="PackedLayout.Layout1555"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.ARGB, PackedLayout.Layout1555, 16, 2)</c>.</remarks>
		ARGB1555 = 0x15331002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.RGBA"/>
		/// ordering and the <see cref="PackedLayout.Layout5551"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.RGBA, PackedLayout.Layout5551, 16, 2)</c>.</remarks>
		RGBA5551 = 0x15441002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.ABGR"/>
		/// ordering and the <see cref="PackedLayout.Layout1555"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.ABGR, PackedLayout.Layout1555, 16, 2)</c>.</remarks>
		ABGR1555 = 0x15731002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.BGRA"/>
		/// ordering and the <see cref="PackedLayout.Layout5551"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.BGRA, PackedLayout.Layout5551, 16, 2)</c>.</remarks>
		BGRA5551 = 0x15841002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.XRGB"/>
		/// ordering and the <see cref="PackedLayout.Layout565"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.XRGB, PackedLayout.Layout565, 16, 2)</c>.</remarks>
		RGB565 = 0x15151002u,

		/// <summary>
		/// A <see cref="PixelType.Packed16"/> format, that uses the <see cref="PackedOrder.XBGR"/>
		/// ordering and the <see cref="PackedLayout.Layout565"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed16, PackedOrder.XBGR, PackedLayout.Layout565, 16, 2)</c>.</remarks>
		BGR565 = 0x15551002u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU8"/> format, that uses <see cref="ArrayOrder.RGB"/>
		/// ordering, with 8 bits (aka 1 byte) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU8, ArrayOrder.RGB, 0, 24, 3)</c>.</remarks>
		RGB24 = 0x17101803u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU8"/> format, that uses <see cref="ArrayOrder.BGR"/>
		/// ordering, with 8 bits (aka 1 byte) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU8, ArrayOrder.BGR, 0, 24, 3)</c>.</remarks>
		BGR24 = 0x17401803u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.XRGB"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.XRGB, PackedLayout.Layout8888, 24, 4)</c>.</remarks>
		XRGB8888 = 0x16161804u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.RGBX"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.RGBX, PackedLayout.Layout8888, 24, 4)</c>.</remarks>
		RGBX8888 = 0x16261804u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.XBGR"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.XBGR, PackedLayout.Layout8888, 24, 4)</c>.</remarks>
		XBGR8888 = 0x16561804u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.BGRX"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.BGRX, PackedLayout.Layout8888, 24, 4)</c>.</remarks>
		BGRX8888 = 0x16661804u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.ARGB"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.ARGB, PackedLayout.Layout8888, 32, 4)</c>.</remarks>
		ARGB8888 = 0x16362004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.RGBA"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.RGBA, PackedLayout.Layout8888, 32, 4)</c>.</remarks>
		RGBA8888 = 0x16462004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.ABGR"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.ABGR, PackedLayout.Layout8888, 32, 4)</c>.</remarks>
		ABGR8888 = 0x16762004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.BGRA"/>
		/// ordering and the <see cref="PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.BGRA, PackedLayout.Layout8888, 32, 4)</c>.</remarks>
		BGRA8888 = 0x16862004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.XRGB"/>
		/// ordering and the <see cref="PackedLayout.Layout2101010"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.XRGB, PackedLayout.Layout2101010, 32, 4)</c>.</remarks>
		XRGB2101010 = 0x16172004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.XBGR"/>
		/// ordering and the <see cref="PackedLayout.Layout2101010"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.XBGR, PackedLayout.Layout2101010, 32, 4)</c>.</remarks>
		XBGR2101010 = 0x16572004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.ARGB"/>
		/// ordering and the <see cref="PackedLayout.Layout2101010"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.ARGB, PackedLayout.Layout2101010, 32, 4)</c>.</remarks>
		ARGB2101010 = 0x16372004u,

		/// <summary>
		/// A <see cref="PixelType.Packed32"/> format, that uses the <see cref="PackedOrder.ABGR"/>
		/// ordering and the <see cref="PackedLayout.Layout2101010"/> layout.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.Packed32, PackedOrder.ABGR, PackedLayout.Layout2101010, 32, 4)</c>.</remarks>
		ABGR2101010 = 0x16772004u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU16"/> format, that uses <see cref="ArrayOrder.RGB"/>
		/// ordering, with 48 bits (aka 6 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU16, ArrayOrder.RGB, 0, 48, 6)</c>.</remarks>
		RGB48 = 0x18103006u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU16"/> format, that uses <see cref="ArrayOrder.BGR"/>
		/// ordering, with 48 bits (aka 6 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU16, ArrayOrder.BGR, 0, 48, 6)</c>.</remarks>
		BGR48 = 0x18403006u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU16"/> format, that uses <see cref="ArrayOrder.RGBA"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU16, ArrayOrder.RGBA, 0, 64, 8)</c>.</remarks>
		RGBA64 = 0x18204008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU16"/> format, that uses <see cref="ArrayOrder.ARGB"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU16, ArrayOrder.ARGB, 0, 64, 8)</c>.</remarks>
		ARGB64 = 0x18304008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU16"/> format, that uses <see cref="ArrayOrder.BGRA"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU16, ArrayOrder.BGRA, 0, 64, 8)</c>.</remarks>
		BGRA64 = 0x18504008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayU16"/> format, that uses <see cref="ArrayOrder.ABGR"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayU16, ArrayOrder.ABGR, 0, 64, 8)</c>.</remarks>
		ABGR64 = 0x18604008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF16"/> format, that uses <see cref="ArrayOrder.RGB"/>
		/// ordering, with 48 bits (aka 6 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF16, ArrayOrder.RGB, 0, 48, 6)</c>.</remarks>
		RGB48F = 0x1a103006u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF16"/> format, that uses <see cref="ArrayOrder.BGR"/>
		/// ordering, with 48 bits (aka 6 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF16, ArrayOrder.BGR, 0, 48, 6)</c>.</remarks>
		BGR48F = 0x1a403006u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF16"/> format, that uses <see cref="ArrayOrder.RGBA"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF16, ArrayOrder.RGBA, 0, 64, 8)</c>.</remarks>
		RGBA64F = 0x1a204008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF16"/> format, that uses <see cref="ArrayOrder.ARGB"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF16, ArrayOrder.ARGB, 0, 64, 8)</c>.</remarks>
		ARGB64F = 0x1a304008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF16"/> format, that uses <see cref="ArrayOrder.BGRA"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF16, ArrayOrder.BGRA, 0, 64, 8)</c>.</remarks>
		BGRA64F = 0x1a504008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF16"/> format, that uses <see cref="ArrayOrder.ABGR"/>
		/// ordering, with 64 bits (aka 8 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF16, ArrayOrder.ABGR, 0, 64, 8)</c>.</remarks>
		ABGR64F = 0x1a604008u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF32"/> format, that uses <see cref="ArrayOrder.RGB"/>
		/// ordering, with 96 bits (aka 12 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF32, ArrayOrder.RGB, 0, 96, 12)</c>.</remarks>
		RGB96F = 0x1b10600cu,

		/// <summary>
		/// A <see cref="PixelType.ArrayF32"/> format, that uses <see cref="ArrayOrder.BGR"/>
		/// ordering, with 96 bits (aka 12 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF32, ArrayOrder.BGR, 0, 96, 12)</c>.</remarks>
		BGR96F = 0x1b40600cu,
		/* SDL_DEFINE_PIXELFORMAT(SDL_PIXELTYPE_ARRAYF32, SDL_ARRAYORDER_BGR, 0, 96, 12), */

		/// <summary>
		/// A <see cref="PixelType.ArrayF32"/> format, that uses <see cref="ArrayOrder.RGBA"/>
		/// ordering, with 128 bits (aka 16 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF32, ArrayOrder.RGBA, 0, 128, 16)</c>.</remarks>
		RGBA128F = 0x1b208010u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF32"/> format, that uses <see cref="ArrayOrder.ARGB"/>
		/// ordering, with 128 bits (aka 16 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF32, ArrayOrder.ARGB, 0, 128, 16)</c>.</remarks>
		ARGB128F = 0x1b308010u,

		/// <summary>
		/// A <see cref="PixelType.ArrayF32"/> format, that uses <see cref="ArrayOrder.BGRA"/>
		/// ordering, with 128 bits (aka 16 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF32, ArrayOrder.BGRA, 0, 128, 16)</c>.</remarks>
		BGRA128F = 0x1b508010u,


		/// <summary>
		/// A <see cref="PixelType.ArrayF32"/> format, that uses <see cref="ArrayOrder.ABGR"/>
		/// ordering, with 128 bits (aka 16 bytes) per pixel.
		/// </summary>
		/// <remarks>This was defined using: <c>DefinePixelFormat(PixelType.ArrayF32, ArrayOrder.ABGR, 0, 128, 16)</c>.</remarks>
		ABGR128F = 0x1b608010u,

		/// <summary>Represents the YUV 4:2:0 8-bit planar mode format. (Y+V+U, 3 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("YV12")</c>.</remarks>
		YV12 = 0x32315659u,

		/// <summary>Represents the YUV 4:2:0 8-bit planar mode format. (Y+U+V, 3 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("IYUV")</c>.</remarks>
		IYUV = 0x56555949u,

		/// <summary>Represents the YUV 4:2:0 8-bit packed mode format. (Y0+U0+Y1+V0, 1 plane).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("YUY2")</c>.</remarks>
		YUY2 = 0x32595559u,

		/// <summary>Represents the YUV 4:2:0 8-bit packed mode format. (U0+Y0+V0+Y1, 1 plane).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("UYVY")</c>.</remarks>
		UYVY = 0x59565955u,

		/// <summary>Represents the YUV 4:2:0 8-bit packed mode format. (Y0+V0+Y1+U0, 1 plane).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("YVYU")</c>.</remarks>
		YVYU = 0x55595659u,

		/// <summary>Represents the YUV 4:2:0 8-bit planar mode format. (Y + U/V interleaved, 2 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("NV12")</c>.</remarks>
		NV12 = 0x3231564eu,

		/// <summary>Represents the YUV 4:2:0 8-bit planar mode format. (Y + V/U interleaved, 2 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("NV21")</c>.</remarks>
		NV21 = 0x3132564eu,

		/// <summary>Represents the YUV 4:2:0 8-bit planar mode format. (Y+U+V, 3 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("I444")</c>. Available since SDL 3.6.0.</remarks>
		I444 = 0x34343449u,

		/// <summary>Represents the YUV 4:2:0 16-bit planar mode format. (Y + U/V interleaved, 2 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("P010")</c>.</remarks>
		P010 = 0x30313050u,

		/// <summary>Represents the YUV 4:2:0 16-bit planar mode format. (Y+U+V, 3 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("I0FL")</c>. Available since SDL 3.6.0.</remarks>
		I0FL = 0x4c463049u,      /* YUV 4:2:0 16-bit planar mode: Y + U + V  (3 planes) (since SDL 3.6.0) */
		/* SDL_DEFINE_PIXELFOURCC('I', '0', 'F', 'L'), */

		/// <summary>Represents the YUV 4:4:4 16-bit planar mode format. (Y+U+V, 3 planes).</summary>
		/// <remarks>This was defined using <c>DefinePixelFourCC("I4FL")</c>. Available since SDL 3.6.0.</remarks>
		I4FL = 0x4c463449u,

		/// <summary>An Android video texture format.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFourCC("OES ")</c> (big <c>O</c>, not zero).</remarks>
		ExternalOES = 0x2053454fu,

		/// <summary>A motion JPEG format, uses <c>MJPG</c> as the FourCC value.</summary>
		/// <remarks>This was defined using: <c>DefinePixelFourCC("MJPG")</c>.</remarks>
		MJPG = 0x47504a4du,
	}
	#endregion
}

/// <summary>
/// Contains the various extensions related to the <see cref="SDL.PixelFormat"/>.
/// </summary>
public static class PixelFormatExtensions
{
	extension(SDL.PixelFormat)
	{
		#region Properties
		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.ABGR"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.RGBA"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat RGBA32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.ABGR8888 : SDL.PixelFormat.RGBA8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.BGRA"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.ARGB"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat ARGB32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.BGRA8888 : SDL.PixelFormat.ARGB8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.ARGB"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.BGRA"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat BGRA32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.ARGB8888 : SDL.PixelFormat.BGRA8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.RGBA"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.ABGR"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat ABGR32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.RGBA8888 : SDL.PixelFormat.ABGR8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.XBGR"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.RGBX"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat RGBX32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.XBGR8888 : SDL.PixelFormat.RGBX8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.BGRX"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.XRGB"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat XRGB32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.BGRX8888 : SDL.PixelFormat.XRGB8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.XRGB"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.BGRX"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat BGRX32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.XRGB8888 : SDL.PixelFormat.BGRX8888;

		/// <summary>
		/// An <see cref="SDL.PixelType.Packed32"/> format, that uses 
		/// the <see cref="SDL.PackedLayout.Layout8888"/> layout.
		/// </summary>
		/// <remarks>
		/// The ordering will be <see cref="SDL.PackedOrder.RGBX"/> on little-endian processors,
		/// and <see cref="SDL.PackedOrder.XBGR"/> on big-endian processors.
		/// </remarks>
		public static SDL.PixelFormat XBGR32 => BitConverter.IsLittleEndian ? SDL.PixelFormat.RGBX8888 : SDL.PixelFormat.XBGR8888;
		#endregion
	}

	extension(SDL.PixelFormat format)
	{
		#region Properties
		/// <summary>The pixel layout for the given pixel format.</summary>
		public SDL.PackedLayout Layout => SDL.GetPixelLayout(format);

		/// <summary>The pixel type for the given pixel format.</summary>
		public SDL.PixelType Type => SDL.GetPixelType(format);

		/// <summary>The pixel order for the given pixel format.</summary>
		/// <remarks>This value will likely be one of the <see cref="SDL.PackedOrder"/>, <see cref="SDL.ArrayOrder"/> or <see cref="SDL.BitmapOrder"/>.</remarks>
		public uint Order => SDL.GetPixelOrder(format);

		/// <summary>The pixel <see cref="SDL.PackedOrder"/> for the given pixel format.</summary>
		public SDL.PackedOrder PackedOrder => SDL.GetPackedOrder(format);

		/// <summary>The pixel <see cref="SDL.BitmapOrder"/> for the given pixel format.</summary>
		public SDL.BitmapOrder BitmapOrder => SDL.GetBitmapOrder(format);

		/// <summary>The pixel <see cref="SDL.ArrayOrder"/> for the given pixel format.</summary>
		public SDL.ArrayOrder ArrayOrder => SDL.GetArrayOrder(format);

		/// <summary>Gets the flags for the given pixel format.</summary>
		public uint Flags => SDL.GetPixelFlags(format);

		/// <summary>Whether the given pixel format is a FourCC format.</summary>
		public bool IsFourCC => SDL.IsPixelFormatFourCC(format);

		/// <summary>Whether the given pixel format is an indexed format.</summary>
		public bool IsIndexed => SDL.IsPixelFormatIndexed(format);

		/// <summary>Whether the given pixel format is a packed format.</summary>
		public bool IsPacked => SDL.IsPixelFormatPacked(format);

		/// <summary>Whether the given pixel format is an array format.</summary>
		public bool IsArray => SDL.IsPixelFormatArray(format);

		/// <summary>Whether the given pixel format is a floating point format.</summary>
		public bool IsFloat => SDL.IsPixelFormatFloat(format);

		/// <summary>Whether the given pixel format has an alpha channel.</summary>
		public bool HasAlpha => SDL.IsPixelFormatAlpha(format);

		/// <summary>Whether the given pixel format is a 10-bit format.</summary>
		public bool Is10Bit => SDL.IsPixelFormat10Bit(format);

		/// <summary>The amount of bits used per pixel in the given pixel format.</summary>
		public int BitsPerPixel => SDL.GetBitsPerPixel(format);

		/// <summary>The amount of bytes used per pixel in the given pixel format.</summary>
		public int BytesPerPixel => SDL.GetBytesPerPixel(format);
		#endregion
	}
}
