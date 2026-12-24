namespace OwlDomain.SDL3;

partial class SDL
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
	/// <see cref="CreateWindowAndRenderer(String, int, int, WindowFlags, out Window, out Renderer)"/>
	/// to avoid the window flickering after creation.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreateWindow</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreateWindow"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(String title, int width, int height, WindowFlags flags);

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
	public static partial bool CreateWindowAndRenderer(String title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);

	/// <summary>Creates a new window with the specified <paramref name="properties"/>.</summary>
	/// <param name="properties">The properties to use to customize the window.</param>
	/// <returns>The window that was created, or <see langword="null"/>, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The window size is a request and may be different than expected based on the desktop layout and window manager policies.
	/// Your application should be prepared to handle a window of any size.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreateWindowWithProperties</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreateWindowWithProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowWithProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindowWithProperties(PropertiesId properties);

	/// <inheritdoc cref="CreateWindowAndRenderer(String, int, int, WindowFlags, out Window, out Renderer)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool CreateWindow(String title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer)
	{
		return CreateWindowAndRenderer(title, width, height, flags, out window, out renderer);
	}

	/// <inheritdoc cref="CreateWindowWithProperties(PropertiesId)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Window CreateWindow(PropertiesId properties) => CreateWindowWithProperties(properties);

	/// <summary>Creates a child popup window for the specified <paramref name="parent"/> window.</summary>
	/// <param name="parent">The parent window.</param>
	/// <param name="offsetX">The x position of the popup window relative to the origin of the <paramref name="parent"/> window.</param>
	/// <param name="offsetY">The y position of the popup window relative to the origin of the <paramref name="parent"/> window.</param>
	/// <param name="width">The width of the popup window.</param>
	/// <param name="height">The height of the popup window.</param>
	/// <param name="flags">The flags to use for the new tooltip/popup window, <see cref="WindowFlags.Tooltip"/> or <see cref="WindowFlags.PopupMenu"/> must be set.</param>
	/// <returns>The newly created popup window, or <see langword="null"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The window size is a request and may be different than expected based on the desktop layout and window manager policies.
	/// Your application should be prepared to handle a window of any size.<br/>
	/// <br/>
	/// The <paramref name="flags"/> must contain at least one of:
	/// <list type="bullet">
	/// <item><see cref="WindowFlags.Tooltip"/>: The popup window is a tooltip and will not pass any input events.</item>
	/// <item><see cref="WindowFlags.PopupMenu"/>: The popup window is a popup menu, the top most popup menu will implicitly gain keyboard focus.</item>
	/// </list>
	/// The following flags are not relevant to popup window creation and will be ignored:
	/// <list type="bullet">
	/// <item><see cref="WindowFlags.Minimized"/>.</item>
	/// <item><see cref="WindowFlags.Maximized"/>.</item>
	/// <item><see cref="WindowFlags.Fullscreen"/>.</item>
	/// <item><see cref="WindowFlags.Borderless"/>.</item>
	/// </list>
	/// The following flags are incompatible with the popup window creation and will cause it to fail:
	/// <list type="bullet">
	/// <item><see cref="WindowFlags.Utility"/>.</item>
	/// <item><see cref="WindowFlags.Modal"/>.</item>
	/// </list>
	/// The parent of a popup window can be either a regular toplevel window, or another popup window.<br/>
	/// <br/>
	/// Popup windows cannot be minimized, maximized, made fullscreen, raised, flash, be made a modal window,
	/// be the parent of a toplevel window, or grab the mouse and/or keyboard. Attempts to do so will fail.<br/>
	/// <br/>
	/// Popup windows implicitly do not have a border/decorations and do not appear
	/// on the taskbar/dock or in lists of windows such as alt-tab menus.<br/>
	/// <br/>
	/// By default, popup window positions will automatically be constrained to keep the entire window within display bounds.
	/// This can be overridden with the <see cref="Window.Properties.ConstrainPopup"/> property.<br/>
	/// <br/>
	/// By default, popup menus will automatically grab keyboard focus from the parent when shown. This behavior can be overridden by
	/// setting the <see cref="WindowFlags.NotFocusable"/> flag, setting the <see cref="Window.Properties.Focusable"/> property to
	/// <see langword="false"/>, or toggling it after creation via the <see cref="SetWindowFocusable(Window, bool)"/> function.<br/>
	/// <br/>
	/// If a parent window is hidden or destroyed, any child popup windows will be recursively hidden or destroyed as well.
	/// Child popup windows not explicitly hidden will be restored when the parent is shown.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreatePopupWindow</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreatePopupWindow"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreatePopupWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreatePopupWindow(Window parent, int offsetX, int offsetY, int width, int height, WindowFlags flags);
	#endregion

	#region Window id functions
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
	public static partial WindowId GetWindowId(Window window);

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
	public static partial void DestroyWindow(Window window);
	#endregion

	#region Window progress state functions
	/// <summary>Sets the state of the progress bar for the task bar icon of the given window.</summary>
	/// <param name="window">The window whose progress bar should be modified.</param>
	/// <param name="state">The progress state.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.4.0 as <c>SDL_SetWindowProgressState</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetWindowProgressState"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetWindowProgressState")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetWindowProgressState(Window window, ProgressState state);

	/// <summary>Gets the state of the progress bar for the task bar icon of the given window.</summary>
	/// <param name="window">The window whose progress bar to query.</param>
	/// <returns>
	/// The progress state of the given <paramref name="window"/>, or <see cref="ProgressState.Invalid"/>
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.4.0 as <c>GetWindowProgressState</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/GetWindowProgressState"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowProgressState")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial ProgressState GetWindowProgressState(Window window);
	#endregion

	#region Window progress value functions
	/// <summary>Sets the value of the progress bar for the task bar icon of the given window.</summary>
	/// <param name="window">The window whose progress bar should be modified.</param>
	/// <param name="value">The progress value in the range of <c>0.0</c> to <c>1.0</c>, any value outside of that range will get clamped.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.4.0 as <c>SDL_SetWindowProgressValue</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetWindowProgressValue"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetWindowProgressValue")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetWindowProgressValue(Window window, float value);

	/// <summary>Gets the value of the progress bar for the task bar icon of the given <paramref name="window"/>.</summary>
	/// <param name="window">The window whose progress bar to query.</param>
	/// <returns>
	/// The progress value in the range of <c>0.0</c> to <c>1.0</c> on success,
	/// or <c>-1.0</c> on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.4.0 as <c>SDL_GetWindowProgressValue</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetWindowProgressValue"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowProgressValue")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial float GetWindowProgressValue(Window window);
	#endregion

	#region State functions
	/// <summary>Sets whether the <paramref name="window"/> may have input focus.</summary>
	/// <param name="window">The window to set the <paramref name="focusable"/> state on.</param>
	/// <param name="focusable">Whether the window should allow input focus.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetWindowFocusable</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetWindowFocusable"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetWindowFocusable")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetWindowFocusable(Window window, [MarshalAs(BoolType)] bool focusable);

	/// <summary>Gets the content scale relative to the pixel size of the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to get the content scale for.</param>
	/// <returns>
	/// The content scale for the given <paramref name="window"/> or <c>0.0</c>
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This is a combination of the window pixel density and the display content scale, and is the expected
	/// scale for displaying content in this window. For example, if a <c>3840x2160</c> window had a display
	/// scale of <c>2.0</c>, the user expects the content to take twice as many pixels and be the same physical
	/// size as if it were being displayed in a <c>1920x1080</c> window with a display scale of <c>1.0</c>.<br/>
	/// <br/>
	/// Conceptually this value corresponds to the scale display setting, and is updated when that
	/// setting is changed, or the window moves to a display with a different scale setting.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetWindowDisplayScale</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetWindowDisplayScale"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowDisplayScale")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial float GetWindowDisplayScale(Window window);
	#endregion

	#region Window surface functions
	/// <summary>Gets the SDL surface associated with the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to query.</param>
	/// <returns>
	/// The surface associated with the given <paramref name="window"/>, or <see langword="null"/>
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// A new surface will be created with the optimal format for the window, if necessary.
	/// This surface will be freed when the window is destroyed. Do not free this surface.<br/>
	/// <br/>
	/// This surface will be invalidated if the window is resized. After resizing a
	/// window this function must be called again to return a valid surface.<br/>
	/// <br/>
	/// You may not combine this with 3D or the rendering API on this window.<br/>
	/// <br/>
	/// This function is affected by <see cref="KnownHints.FrameBufferAcceleration"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetWindowSurface</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetWindowSurface"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowSurface")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Surface GetWindowSurface(Window window);

	/// <summary>Checks whether the given <paramref name="window"/> has a surface associated with it.</summary>
	/// <param name="window">The window to query.</param>
	/// <returns><see langword="true"/> if there is a surface associated with the given <paramref name="window"/>, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_WindowHasSurface</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WindowHasSurface"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_WindowHasSurface")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool WindowHasSurface(Window window);

	/// <summary>Destroys the surface associated with the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to update.</param>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_DestroyWindowSurface</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DestroyWindowSurface"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindowSurface")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool DestroyWindowSurface(Window window);

	/// <summary>Gets the <paramref name="vsync"/> value for the surface associated with the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to query.</param>
	/// <param name="vsync">An int filled with the current vertical refresh sync interval.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The <paramref name="vsync"/> value could either be <see cref="Surface.VSyncDisabled"/>, <see cref="Surface.VSyncAdaptive"/>
	/// or an integer that follows the semantics of:
	/// <list type="bullet">
	/// <item><c>1</c>: Synchronizes the surface presentation with every vertical refresh.</item>
	/// <item><c>2</c>: Synchronizes the surface presentation with every 2nd vertical refresh.</item>
	/// <item><c>3</c>: Synchronizes the surface presentation with every 3rd vertical refresh, and so on.</item>
	/// </list>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetWindowSurfaceVSync</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetWindowSurfaceVSync"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowSurfaceVSync")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetWindowSurfaceVSync(Window window, out int vsync);

	/// <summary>Sets the <paramref name="vsync"/> mode for the surface associated with the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to set the <paramref name="vsync"/> mode for.</param>
	/// <param name="vsync">The vsync mode to set for the surface associated with the given <paramref name="window"/>.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The <paramref name="vsync"/> value could either be <see cref="Surface.VSyncDisabled"/>, <see cref="Surface.VSyncAdaptive"/>
	/// or an integer that follows the semantics of:
	/// <list type="bullet">
	/// <item><c>1</c>: Synchronizes the surface presentation with every vertical refresh.</item>
	/// <item><c>2</c>: Synchronizes the surface presentation with every 2nd vertical refresh.</item>
	/// <item><c>3</c>: Synchronizes the surface presentation with every 3rd vertical refresh, and so on.</item>
	/// </list>
	/// Not every value is supported by every driver, so you should check the return value to see whether the requested setting is supported.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetWindowSurfaceVSync</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetWindowSurfaceVSync"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetWindowSurfaceVSync")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetWindowSurfaceVSync(Window window, int vsync);

	/// <summary>Copies the surface associated with the given <paramref name="window"/> to the screen.</summary>
	/// <param name="window">The window to update.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This is the function you use to reflect any changes to the surface on the screen.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_UpdateWindowSurface</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_UpdateWindowSurface"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_UpdateWindowSurface")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool UpdateWindowSurface(Window window);
	#endregion

	#region Screensaver functions
	/// <summary>Checks whether the screensaver is currently enabled.</summary>
	/// <returns><see langword="true"/> if the screensaver is currently enabled, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// The screen saver is disabled by default, but this may be changed by <see cref="KnownHints.VideoAllowScreenSaver"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_ScreenSaverEnabled</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ScreenSaverEnabled"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_ScreenSaverEnabled")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool ScreenSaverEnabled();

	/// <summary>Prevents the screen from being blanked by a screensaver.</summary>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If you disable the screensaver, it is automatically re-enabled when SDL quits.<br/>
	/// <br/>
	/// The screen saver is disabled by default, but this may be changed by <see cref="KnownHints.VideoAllowScreenSaver"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_DisableScreenSaver</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DisableScreenSaver"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_DisableScreenSaver")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool DisableScreenSaver();

	/// <summary>Allows the screen to be blanked by a screensaver.</summary>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If you disable the screensaver, it is automatically re-enabled when SDL quits.<br/>
	/// <br/>
	/// The screen saver is disabled by default, but this may be changed by <see cref="KnownHints.VideoAllowScreenSaver"/>.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_EnableScreenSaver</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_EnableScreenSaver"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_EnableScreenSaver")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool EnableScreenSaver();
	#endregion
}
