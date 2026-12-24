namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Functions
	/// <summary>Frees the allocated <paramref name="memory"/>.</summary>
	/// <param name="memory">A pointer to the allocated memory, or <see langword="null"/>.</param>
	/// <remarks>
	/// The <paramref name="memory"/> pointer is no longer valid after calling this function, and it cannot be dereferenced anymore.<br/>
	/// <br/>
	/// If the given <paramref name="memory"/> pointer is <see langword="null"/> then this function does nothing.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_free</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_free"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_free")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void Free(void* memory);
	#endregion
}
