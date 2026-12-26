namespace OwlDomain.SDL3;

partial class SDL
{
	#region Get render driver functions
	/// <summary>Gets the number of 2D rendering drivers available for the current display.</summary>
	/// <returns>The number of built in render drivers available for the current display.</returns>
	/// <remarks>
	/// A render driver is a set of code that handles rendering and texture management on a particular display.
	/// Normally there is only one, but some drivers may have several available with different capabilities.
	/// <br/><br/>
	/// There may be none if SDL was compiled without render support.
	/// <br/><br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetNumRenderDrivers</c>, and it is thread safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetNumRenderDrivers"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetNumRenderDrivers")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial int GetNumRenderDrivers();

	/// <summary>Gets te name of a built in 2D rendering driver.</summary>
	/// <param name="index">The index of the rendering driver, between <c>0</c> (inclusive) and <see cref="GetNumRenderDrivers"/> (exclusive).</param>
	/// <returns>
	/// The name of the rendering driver for the given <paramref name="index"/>, or
	/// <see langword="null"/> if an invalid <paramref name="index"/> was specified.
	/// </returns>
	/// <remarks>
	/// The list of rendering drivers is given in the order that they are normally initialized by default;
	/// the drivers that seem more reasonable to choose first (as far as the SDL developers believe) are earlier in the list.
	/// The names of drivers are all simple, low-ASCII identifiers, like <c>opengl</c>, <c>direct3d12</c> or <c>metal</c>.
	/// These never have Unicode characters, and are not meant to be proper names.
	/// <br/><br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRenderDriver</c>, and it is thread safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRenderDriver"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRenderDriver")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetRenderDriver(int index);

	/// <summary>Gets a list of the available 2D rendering drivers.</summary>
	/// <returns>A list of the available rendering drivers.</returns>
	/// <remarks>
	/// The list of rendering drivers is given in the order that they are normally initialized by default;
	/// the drivers that seem more reasonable to choose first (as far as the SDL developers believe) are earlier in the list.
	/// The names of drivers are all simple, low-ASCII identifiers, like <c>opengl</c>, <c>direct3d12</c> or <c>metal</c>.
	/// These never have Unicode characters, and are not meant to be proper names.
	/// </remarks>
	public static IReadOnlyList<string> GetRenderDrivers()
	{
		int count = GetNumRenderDrivers();
		string[] drivers = new string[count];

		for (int i = 0; i < count; i++)
		{
			string? driver = GetRenderDriver(i);
			Debug.Assert(driver is not null, "SDL shouldn't report invalid drivers in this situation.");

			drivers[i] = driver ?? "error";
		}

		return drivers;
	}
	#endregion

	#region Create renderer functions
	/// <summary>Creates a 2D rendering context for a <paramref name="window"/>.</summary>
	/// <param name="window">The window to create the rendering context for.</param>
	/// <param name="name">The name of the rendering driver to initialize, or <see langword="null"/> to let SDL choose.</param>
	/// <returns>The created rendering context, or <see langword="null"/> if there was an error, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If you want a specific renderer then you can specify its <paramref name="name"/> here.
	/// A list of the available renderers can be obtained by calling <see cref="GetRenderDriver(int)"/> or <see cref="GetRenderDrivers"/>.
	/// <br/>
	/// If <paramref name="name"/> is a comma-separated list, then SDL will try each name in the listed order, until one succeeds or all of them fail.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreateRenderer</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreateRenderer"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(Window window, String name);
	#endregion

	#region Destroy renderer functions
	/// <summary>Destroy the rendering context for a window and free all associated textures.</summary>
	/// <param name="renderer">The rendering context to destroy.</param>
	/// <remarks>
	/// This should be called before destroying the associated window.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_DestroyRenderer</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DestroyRenderer"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyRenderer(Renderer renderer);
	#endregion

	#region Render present functions
	/// <summary>Updates the screen with any rendering performed since the previous call.</summary>
	/// <param name="renderer">The rendering context.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// SDL's rendering functions operate on a back buffer; that is, calling a rendering function does not directly draw to the screen, but rather it updates the back buffer.
	/// As such, you compose your entire scene and present the composed back buffer to the screen as a complete picture.<br/>
	/// <br/>
	/// Therefore, when using SDL's rendering API, one does all drawing intended for the frame, and
	/// then calls this function once per frame to present the final drawing to the user.<br/>
	/// <br/>
	/// The back buffer should be considered invalidated after each present; do not assume that previous contents will exist between frames.
	/// You are strongly encouraged to call <see cref="RenderClear(Renderer)"/> to initialize the back buffer before starting each new frame's drawing.<br/>
	/// <br/>
	/// Please note, that in case of rendering to a texture - there is no need to call <see cref="RenderPresent(Renderer)"/>
	/// after drawing needed objects to a texture, and it should not be done.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_RenderPresent</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_RenderPresent"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_RenderPresent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool RenderPresent(Renderer renderer);
	#endregion

	#region Render clear functions
	/// <summary>Clears the current rendering target with the current drawing color.</summary>
	/// <param name="renderer">The rendering context.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function clears the entire rendering target, ignoring the viewport and the clip rectangle.
	/// Note, that clearing will also set/fill all pixels of the rendering target to current renderer draw color.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_RenderClear</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_RenderClear"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_RenderClear")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool RenderClear(Renderer renderer);
	#endregion

	#region Renderer state functions
	/// <summary>Gets the output size in pixels of the rendering context.</summary>
	/// <param name="renderer">The rendering context.</param>
	/// <param name="width">The width value in pixels.</param>
	/// <param name="height">The height value in pixels.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This returns the true output size in pixels, ignoring any render targets or logical size and presentation. For the output size of the
	/// current rendering target, with logical size adjustments, use <see cref="GetCurrentRenderOutputSize(Renderer, out int, out int)"/> instead.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRenderOutputSize</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRenderOutputSize"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRenderOutputSize")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRenderOutputSize(Renderer renderer, out int width, out int height);

	/// <summary>Gets the output size in pixels of the rendering context.</summary>
	/// <param name="renderer">The rendering context.</param>
	/// <param name="size">The output size in pixels.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This returns the true output size in pixels, ignoring any render targets or logical size and presentation. For the output size of the
	/// current rendering target, with logical size adjustments, use <see cref="GetCurrentRenderOutputSize(Renderer, out Size)"/> instead.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRenderOutputSize</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRenderOutputSize"/>.
	/// </remarks>
	public static bool GetRenderOutputSize(Renderer renderer, out Size size)
	{
		if (GetRenderOutputSize(renderer, out int width, out int height))
		{
			size = new(width, height);
			return true;
		}

		size = default;
		return false;
	}

	/// <summary>Gets the current output size in pixels of the rendering context.</summary>
	/// <param name="renderer">The rendering context.</param>
	/// <param name="width">The current width value in pixels.</param>
	/// <param name="height">The current height value in pixels.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If a rendering target is active, this will return the size of the rendering target in pixels, otherwise return
	/// the value of <see cref="GetRenderOutputSize(Renderer, out int, out int)"/>. Rendering target or not, the output will
	/// be adjusted by the current logical presentation state, dictated by SDL_SetRenderLogicalPresentation().<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetCurrentRenderOutputSize</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetCurrentRenderOutputSize"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetCurrentRenderOutputSize")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetCurrentRenderOutputSize(Renderer renderer, out int width, out int height);

	/// <summary>Gets the current output size in pixels of the rendering context.</summary>
	/// <param name="renderer">The rendering context.</param>
	/// <param name="size">The current size in pixels.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// If a rendering target is active, this will return the size of the rendering target in pixels, otherwise return
	/// the value of <see cref="GetRenderOutputSize(Renderer, out Size)"/>. Rendering target or not, the output will
	/// be adjusted by the current logical presentation state, dictated by SDL_SetRenderLogicalPresentation().<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetCurrentRenderOutputSize</c>, and it should only be called on the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetCurrentRenderOutputSize"/>.
	/// </remarks>
	public static bool GetCurrentRenderOutputSize(Renderer renderer, out Size size)
	{
		if (GetCurrentRenderOutputSize(renderer, out int width, out int height))
		{
			size = new(width, height);
			return true;
		}

		size = default;
		return false;
	}
	#endregion
}
