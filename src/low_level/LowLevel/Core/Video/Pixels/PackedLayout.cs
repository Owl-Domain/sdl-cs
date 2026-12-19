namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the packed component layout.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_PackedLayout</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PackedLayout"/>.
	/// </remarks>
	public enum PackedLayout : uint
	{
		/// <summary>No packing layout.</summary>
		None,

		/// <summary>A <c>3-3-2</c> bit layout (8 bits total, spanning 1 byte).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout332,

		/// <summary>A <c>4-4-4-4</c> bit layout (16 bits total, spanning 2 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout4444,

		/// <summary>A <c>1-5-5-5</c> bit layout (16 bits total, spanning 2 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout1555,

		/// <summary>A <c>5-5-5-1</c> bit layout (16 bits total, spanning 2 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout5551,

		/// <summary>A <c>5-6-5</c> bit layout (16 bits total, spanning 2 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout565,

		/// <summary>An <c>8-8-8-8</c> bit layout (32 bits total, spanning 4 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout8888,

		/// <summary>A <c>2-10-10-10</c> bit layout (32 bits total, spanning 4 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout2101010,

		/// <summary>A <c>10-10-10-2</c> bit layout (32 bits total, spanning 4 bytes).</summary>
		/// <remarks>The meaning of each bit set will depending on the <see cref="PixelFormat"/>.</remarks>
		Layout1010102
	}
	#endregion
}
