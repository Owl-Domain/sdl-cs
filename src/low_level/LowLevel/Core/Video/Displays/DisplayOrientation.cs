namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// An enumeration of different ways in which a display can be rotated.<br/>
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_DisplayOrientation</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DisplayOrientation"/>.
	/// </remarks>
	public enum DisplayOrientation : int
	{
		/// <summary>The display orientation can't be determined.</summary>
		Unknown,

		/// <summary>The display is in landscape mode, with the right side up (top side facing left), relative to portrait mode.</summary>
		Landscape,

		/// <summary>The display is in landscape mode, with the left side up (top side facing right), relative to portrait mode.</summary>
		LandscapeFlipped,

		/// <summary>The display is in portrait mode.</summary>
		Portrait,

		/// <summary>The display is in portrait mode, upside down.</summary>
		PortraitFlipped,
	}
	#endregion
}
