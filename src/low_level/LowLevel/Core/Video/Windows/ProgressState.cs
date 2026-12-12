namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// An enumeration of window progress states.<br/>
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.8 as <c>SDL_ProgressState</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ProgressState"/>.
	/// </remarks>
	public enum ProgressState : int
	{
		/// <summary>An invalid progress state indicating an error.</summary>
		/// <remarks>Call <see cref="GetError"/> for more information.</remarks>
		Invalid = -1,

		/// <summary>No progress bar is shown.</summary>
		None = 0,

		/// <summary>A progress bar in an indeterminate state is shown.</summary>
		Indeterminate = 1,

		/// <summary>A progress bar in a normal state is shown.</summary>
		Normal = 2,

		/// <summary>A progress bar in a paused state is shown.</summary>
		Paused = 3,

		/// <summary>The progress bar is shown in a state indicating that the application had an error.</summary>
		Error = 4,
	}
	#endregion
}
