namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the array component order, high bit -&gt; low bit.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_ArrayOrder</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ArrayOrder"/>.
	/// </remarks>
	public enum ArrayOrder : uint
	{
		/// <summary>No array order?</summary>
		None,

		/// <summary>Red, green, blue.</summary>
		RGB,

		/// <summary>Red, green, blue, alpha.</summary>
		RGBA,

		/// <summary>Alpha, red, green, blue.</summary>
		ARGB,

		/// <summary>Blue, green, red.</summary>
		BGR,

		/// <summary>Blue, green, red, alpha.</summary>
		BGRA,

		/// <summary>Alpha, blue, green, red.</summary>
		ABGR
	}
	#endregion
}
