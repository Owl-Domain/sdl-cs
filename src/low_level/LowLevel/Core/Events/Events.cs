namespace OwlDomain.SDL3.LowLevel;

partial class SDL
{
	#region Functions
	/// <summary>
	/// Polls for any currently pending events.
	/// </summary>
	/// <param name="event">The next available event, or <see langword="default"/>.</param>
	/// <returns><see langword="true"/> if an <paramref name="event"/> was obtained, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_PollEvent</c> and it should only be called from the main thread.
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PollEvent"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_PollEvent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool PollEvent(out SDLEvent @event);
	#endregion
}
