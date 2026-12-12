namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// An enumeration of different system themes.<br/>
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_SystemTheme</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SystemTheme"/>.
	/// </remarks>
	public enum SystemTheme : int
	{
		/// <summary>Unknown system theme.</summary>
		Unknown,

		/// <summary>A light colored system theme.</summary>
		Light,

		/// <summary>A dark colored system theme.</summary>
		Dark
	}
	#endregion
}
