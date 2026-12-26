namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Display mode functions
	/// <summary>Get information about the current display mode.</summary>
	/// <param name="displayId">The id of the display to query.</param>
	/// <returns>The current display mode, or <see langword="null"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// There's a difference between this function and <see cref="GetDesktopDisplayMode(DisplayId)"/> when SDL runs fullscreen and has
	/// changed the resolution. In that case this function will return the current display mode, and not the previous native display mode.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetCurrentDisplayMode</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetCurrentDisplayMode"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetCurrentDisplayMode")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayMode GetCurrentDisplayMode(DisplayId displayId);

	/// <summary>Get information about the desktop's display mode.</summary>
	/// <param name="displayId">The id of the display to query.</param>
	/// <returns>The desktop display mode, or <see langword="null"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// There's a difference between this function and <see cref="GetCurrentDisplayMode(DisplayId)"/> when SDL runs fullscreen and has
	/// changed the resolution. In that case this function will return the previous native display mode, and not the current display mode.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDesktopDisplayMode</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDesktopDisplayMode"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDesktopDisplayMode")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayMode GetDesktopDisplayMode(DisplayId displayId);

	/// <summary>Gets a list of fullscreen display modes available on a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to query.</param>
	/// <param name="count">The amount of display modes returned.</param>
	/// <returns>
	/// A pointer to an array of the available display modes, or <see langword="null"/> on failure.
	/// You should call <see cref="Free"/> when you're done with the list pointer.
	/// </returns>
	/// <remarks>
	/// The display modes are sorted in following priority:
	/// <list type="bullet">
	/// <item>Width: Largest to smallest.</item>
	/// <item>Height: Largest to smallest.</item>
	/// <item>Bits per pixel: More colors to fewer colors..</item>
	/// <item>Packed pixel layout: Largest to smallest..</item>
	/// <item>Refresh rate: Highest to lowest.</item>
	/// <item>Pixel density: Lowest to highest.</item>
	/// </list>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetFullscreenDisplayModes</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetFullscreenDisplayModes"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetFullscreenDisplayModes")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayMode* GetFullscreenDisplayModes(DisplayId displayId, out int count);

	/// <summary>Gets a list of fullscreen display modes available on a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to query.</param>
	/// <param name="memory">
	/// /// A pointer to an array of the available display modes, or <see langword="null"/> on failure.
	/// You should call <see cref="Free"/> when you're done with the list pointer.
	/// </param>
	/// <returns>An array of the available display modes.</returns>
	/// <remarks>
	/// The display modes are sorted in following priority:
	/// <list type="bullet">
	/// <item>Width: Largest to smallest.</item>
	/// <item>Height: Largest to smallest.</item>
	/// <item>Bits per pixel: More colors to fewer colors..</item>
	/// <item>Packed pixel layout: Largest to smallest..</item>
	/// <item>Refresh rate: Highest to lowest.</item>
	/// <item>Pixel density: Lowest to highest.</item>
	/// </list>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetFullscreenDisplayModes</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetFullscreenDisplayModes"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan<DisplayMode> GetFullscreenDisplayModes(DisplayId displayId, out void* memory)
	{
		memory = GetFullscreenDisplayModes(displayId, out int count);
		return new(memory, count);
	}

	/// <summary>Gets a list of fullscreen display modes available on a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to query.</param>
	/// <param name="error">The error message from <see cref="GetError"/> in case of a failure.</param>
	/// <returns>An array of the available display modes.</returns>
	/// <remarks>
	/// The display modes are sorted in following priority:
	/// <list type="bullet">
	/// <item>Width: Largest to smallest.</item>
	/// <item>Height: Largest to smallest.</item>
	/// <item>Bits per pixel: More colors to fewer colors..</item>
	/// <item>Packed pixel layout: Largest to smallest..</item>
	/// <item>Refresh rate: Highest to lowest.</item>
	/// <item>Pixel density: Lowest to highest.</item>
	/// </list>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetFullscreenDisplayModes</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetFullscreenDisplayModes"/>.
	/// </remarks>
	public static ReadOnlySpan<DisplayMode> GetFullscreenDisplayModes(DisplayId displayId, out string? error)
	{
		DisplayMode* memory = GetFullscreenDisplayModes(displayId, out int count);
		if (memory is null)
		{
			error = GetError();
			return [];
		}

		DisplayMode[] displayModes = new DisplayMode[count];
		ReadOnlySpan<DisplayMode> span = new(memory, count);

		span.CopyTo(displayModes);
		Free(memory);

		error = null;
		return displayModes;
	}

	/// <summary>Gets a list of fullscreen display modes available on a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to query.</param>
	/// <returns>An array of the available display modes.</returns>
	/// <remarks>
	/// The display modes are sorted in following priority:
	/// <list type="bullet">
	/// <item>Width: Largest to smallest.</item>
	/// <item>Height: Largest to smallest.</item>
	/// <item>Bits per pixel: More colors to fewer colors..</item>
	/// <item>Packed pixel layout: Largest to smallest..</item>
	/// <item>Refresh rate: Highest to lowest.</item>
	/// <item>Pixel density: Lowest to highest.</item>
	/// </list>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetFullscreenDisplayModes</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetFullscreenDisplayModes"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan<DisplayMode> GetFullscreenDisplayModes(DisplayId displayId) => GetFullscreenDisplayModes(displayId, out string? error);
	#endregion

	#region Get displays functions
	/// <summary>Gets a list of the currently connected displays.</summary>
	/// <param name="count">The amount of displays returned.</param>
	/// <returns>
	/// A pointer to the array filled with the display ids. You should call <see cref="Free"/> when the pointer is no longer needed.<br/>
	/// <br/>
	/// The pointer may be <see langword="null"/> if the function failed, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplays</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplays"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplays")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayId* GetDisplays(out int count);

	/// <summary>Gets a list of the currently connected displays.</summary>
	/// <param name="memory">
	/// A pointer to the array filled with the display ids. You should call <see cref="Free"/> when the pointer is no longer needed.<br/>
	/// <br/>
	/// The pointer may be <see langword="null"/> if the function failed, call <see cref="GetError"/> for more information.
	/// </param>
	/// <returns>A list of the ids of the currently connected displays.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplays</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplays"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan<DisplayId> GetDisplays(out void* memory)
	{
		memory = GetDisplays(out int count);
		return new(memory, count);
	}

	/// <summary>Gets a list of the currently connected displays.</summary>
	/// <param name="error">The error message from <see cref="GetError"/> in case of a failure.</param>
	/// <returns>
	/// A list of the ids of the currently connected displays.<br/>
	/// <br/>
	/// The returned array is a copy of the array returned by SDL, and it does not require any manual cleanup on your part.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplays</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplays"/>.
	/// </remarks>
	public static ReadOnlySpan<DisplayId> GetDisplays(out string? error)
	{
		DisplayId* memory = GetDisplays(out int count);
		if (memory is null)
		{
			error = GetError();
			return [];
		}

		DisplayId[] ids = new DisplayId[count];
		ReadOnlySpan<DisplayId> span = new(memory, count);

		span.CopyTo(ids);
		Free(memory);

		error = null;
		return ids;
	}

	/// <summary>Gets a list of the currently connected displays.</summary>
	/// <returns>
	/// A list of the ids of the currently connected displays.<br/>
	/// <br/>
	/// The returned array is a copy of the array returned by SDL, and it does not require any manual cleanup on your part.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplays</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplays"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan<DisplayId> GetDisplays() => GetDisplays(out string? _);
	#endregion

	#region State functions
	/// <summary>Gets the name of a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to get the name for.</param>
	/// <returns>
	/// The name of the display with the given <paramref name="displayId"/>, or
	/// <see langword="null"/> on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayName</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayName"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayName")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetDisplayName(DisplayId displayId);

	/// <summary>Gets the properties for a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to get the properties for.</param>
	/// <returns>
	/// The properties of the display with the given <paramref name="displayId"/>,
	/// or <c>0</c> on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// A display can have the following properties:
	/// <list type="bullet">
	/// <item><see cref="Display.Properties.HdrEnabled"/>.</item>
	/// <item><see cref="Display.Properties.KmsDrmPanelOrientation"/>.</item>
	/// <item><see cref="Display.Properties.WaylandWlOutput"/>.</item>
	/// <item><see cref="Display.Properties.WindowsHMonitor"/>.</item>
	/// </list>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayProperties</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial PropertiesId GetDisplayProperties(DisplayId displayId);

	/// <summary>Gets the desktop area represented by a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to get the bounds for.</param>
	/// <param name="bounds">The bounds for a display with the given <paramref name="displayId"/>.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The primary display is often located at <c>(0, 0)</c>, but may be placed at a different location depending on monitor layout.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayBounds</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayBounds"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayBounds")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetDisplayBounds(DisplayId displayId, out Rectangle bounds);

	/// <summary>Gets the usable desktop area represented by a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to get the usable bounds for.</param>
	/// <param name="bounds">The usable bounds for a display with the given <paramref name="displayId"/>.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This is the same area as <see cref="GetDisplayBounds(DisplayId, out Rectangle)"/> reports,
	/// but with portions reserved by the system removed. For example, on Apple's macOS,
	/// this subtracts the area occupied by the menu bar and dock.<br/>
	/// <br/>
	/// Setting a window to be fullscreen generally bypasses these unusable areas, so these
	/// are good guidelines for the maximum space available to a non-fullscreen window.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayUsableBounds</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayUsableBounds"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayUsableBounds")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetDisplayUsableBounds(DisplayId displayId, out Rectangle bounds);

	/// <summary>Gets the content scale for a display with the given <paramref name="displayId"/>.</summary>
	/// <param name="displayId">The id of the display to get the content scale for.</param>
	/// <returns>
	/// The content scale for the display with the given <paramref name="displayId"/>,
	/// or <c>0.0</c> on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// The content scale is the expected scale for content based on the DPI settings of the display.
	/// For example, a 4K display might have a <c>2.0</c> (200%) display scale, which means that the
	/// user expects UI elements to be twice as big on this display, to aid in readability.<br/>
	/// <br/>
	/// After window creation, <see cref="GetWindowDisplayScale(Window)"/> should be used to query the
	/// content scale factor for individual windows instead of querying the display for a window and
	/// calling this function, as the per-window content scale factor may differ from the base value
	/// of the display it is on, particularly on high-DPI and/or multi-monitor desktop configurations.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayContentScale</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayContentScale"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayContentScale")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial float GetDisplayContentScale(DisplayId displayId);
	#endregion

	#region Get display for functions
	/// <summary>Gets the display that contains the given <paramref name="point"/>.</summary>
	/// <param name="point">The point to get the display for.</param>
	/// <returns>
	/// The display that contains the given <paramref name="point"/>, or <c>0</c>
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayForPoint</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayForPoint"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayForPoint")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayId GetDisplayForPoint(in Point point);

	/// <summary>
	/// Gets the display that entirely contains the given <paramref name="area"/>,
	/// or is the closest to the center of the given <paramref name="area"/>.
	/// </summary>
	/// <param name="area">The area to get the display for.</param>
	/// <returns>
	/// The display that contains the given <paramref name="area"/>, or <c>0</c>
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayForRect</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayForRect"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayForRect")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayId GetDisplayForRectangle(in Rectangle area);

	/// <summary>Gets the display that contains the center of the given <paramref name="window"/>.</summary>
	/// <param name="window">The window to get the display for.</param>
	/// <returns>
	/// The display that contains the given <paramref name="window"/>, or <c>0</c>
	/// on failure, call <see cref="GetError"/> for more information.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetDisplayForWindow</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetDisplayForWindow"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetDisplayForWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial DisplayId GetDisplayForWindow(Window window);

	/// <inheritdoc cref="GetDisplayForPoint(in Point)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static DisplayId GetDisplayFor(Point point) => GetDisplayForPoint(point);

	/// <inheritdoc cref="GetDisplayForRectangle(in Rectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static DisplayId GetDisplayFor(Rectangle rectangle) => GetDisplayForRectangle(rectangle);

	/// <inheritdoc cref="GetDisplayForWindow(Window)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static DisplayId GetDisplayFor(Window window) => GetDisplayForWindow(window);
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
