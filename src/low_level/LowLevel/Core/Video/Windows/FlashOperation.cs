namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// An enumeration of different ways in which a window can be flashed in.<br/>
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_FlashOperation</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_FlashOperation"/>.
	/// </remarks>
	public enum FlashOperation : int
	{
		/// <summary>cancel any ongoing window flashing operation.</summary>
		Cancel,

		/// <summary>Briefly flash the window to attract the users attention.</summary>
		Briefly,

		/// <summary>Continue flashing the window until it receives focus.</summary>
		UntilFocused,
	}
	#endregion
}
