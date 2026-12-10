namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Create window functions
	/// <summary>Creates a window with the specified dimensions and <paramref name="flags"/>.</summary>
	/// <param name="title">The title of the window.</param>
	/// <param name="width">The width of the window.</param>
	/// <param name="height">The height of the window.</param>
	/// <param name="flags">The initial flags used to customize the creation of the window.</param>
	/// <returns>The created window, or <see langword="null"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The window size is a request and may be different than expected based on the desktop layout and window manager policies.
	/// Your application should be prepared to handle a window of any size.<br/>
	/// <br/>
	/// If you intend to use this window with a <see cref="Renderer"/>, then you should call
	/// <see cref="CreateWindowAndRenderer(byte*, int, int, WindowFlags, out void*, out void*)"/>
	/// to avoid the window flickering after creation.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreateWindow</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreateWindow"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(byte* title, int width, int height, WindowFlags flags);

	/// <inheritdoc cref="CreateWindow(byte*, int, int, WindowFlags)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags);

	/// <inheritdoc cref="CreateWindow(byte*, int, int, WindowFlags)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(string title, int width, int height, WindowFlags flags);
	#endregion

	#region Create window & renderer functions
	/// <summary>Creates a <paramref name="window"/> with the specific configuration, along with a default <paramref name="renderer"/>.</summary>
	/// <param name="title">The title of the window.</param>
	/// <param name="width">The width of the window.</param>
	/// <param name="height">The height of the window.</param>
	/// <param name="flags">The initial flags used to customize the creation of the window.</param>
	/// <param name="window">The created window, or <see langword="null"/> on failure.</param>
	/// <param name="renderer">The created renderer, or <see langword="null"/> on failure.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The window size is a request and may be different than expected based on the desktop layout and window manager policies.
	/// Your application should be prepared to handle a window of any size.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreateWindowAndRenderer</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreateWindowAndRenderer"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(byte* title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	/// <inheritdoc cref="CreateWindowAndRenderer(byte*, int, int, WindowFlags, out void*, out void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(byte* title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);

	/// <inheritdoc cref="CreateWindowAndRenderer(byte*, int, int, WindowFlags, out void*, out void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	/// <inheritdoc cref="CreateWindowAndRenderer(byte*, int, int, WindowFlags, out void*, out void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);

	/// <inheritdoc cref="CreateWindowAndRenderer(byte*, int, int, WindowFlags, out void*, out void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(string title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	/// <inheritdoc cref="CreateWindowAndRenderer(byte*, int, int, WindowFlags, out void*, out void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(string title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);
	#endregion

	#region Get window id functions
	/// <summary>Gets the numeric id of the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to get the numeric id for.</param>
	/// <returns>The id of the window, or <c>0</c> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The numeric id is what <see cref="WindowEvent.WindowId"/> references.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetWindowID</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetWindowID"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial WindowId GetWindowId(void* window);

	/// <inheritdoc cref="GetWindowId(void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial WindowId GetWindowId(Window window);
	#endregion

	#region Get window from id functions
	/// <summary>Gets a window from a stored window <paramref name="id"/>.</summary>
	/// <param name="id">The id of the window.</param>
	/// <returns>
	/// Returns the window associated with the given <paramref name="id"/>, or <see langword="null"/>
	/// if it doesn't exist. Call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// The numeric id is what <see cref="WindowEvent.WindowId"/> references.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetWindowFromID</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetWindowFromID"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowFromID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window GetWindowFromId(uint id);

	/// <inheritdoc cref="GetWindowFromId(uint)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowFromID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window GetWindowFromId(WindowId id);
	#endregion

	#region Destroy window functions
	/// <summary>Destroys the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to destroy.</param>
	/// <remarks>
	/// Any child windows owned by the window will be recursively destroyed as well.<br/>
	/// <br/>
	/// Note that on some platforms, the visible window may not actually be removed from the screen until the SDL event loop is pumped again.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_DestroyWindow</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DestroyWindow"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyWindow(void* window);

	/// <inheritdoc  cref="DestroyWindow(void*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyWindow(Window window);
	#endregion
}
