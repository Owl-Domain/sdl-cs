namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the packed component order, high bit -&gt; low bit.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_PackedOrder</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PackedOrder"/>.
	/// </remarks>
	public enum PackedOrder : uint
	{
		/// <summary>No packing order?</summary>
		None,

		/// <summary>Ignored, red, green, blue.</summary>
		XRGB,

		/// <summary>Red, green, blue, ignored.</summary>
		RGBX,

		/// <summary>Alpha, red, green, blue.</summary>
		ARGB,

		/// <summary>Red, green, blue, alpha.</summary>
		RGBA,

		/// <summary>Ignored, blue, green, red.</summary>
		XBGR,

		/// <summary>Blue, green, red, ignored.</summary>
		BGRX,

		/// <summary>Alpha, blue, green, red.</summary>
		ABGR,

		/// <summary>Blue, green, red, alpha.</summary>
		BGRA
	}
	#endregion
}
