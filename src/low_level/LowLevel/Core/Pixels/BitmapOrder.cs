namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the packed component order, high bit -&gt; low bit.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_BitmapOrder</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_BitmapOrder"/>.
	/// </remarks>
	public enum BitmapOrder : uint
	{
		/// <summary>No bitmap order?</summary>
		None,

		/// <summary>The bitmap order of 4321.</summary>
		/// <remarks>This is available since SDL 3.2.0 as <c>SDL_BITMAPORDER_4321</c>.</remarks>
		HighToLow,

		/// <summary>The bitmap order of 1234.</summary>
		/// <remarks>This is available since SDL 3.2.0 as <c>SDL_BITMAPORDER_1234</c>.</remarks>
		LowToHigh,
	}
	#endregion
}
