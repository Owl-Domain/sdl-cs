namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>The initialization flags for <see cref="Init(InitFlags)"/> and <see cref="InitSubSystem(InitFlags)"/>.</summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_WindowFlags</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WindowFlags"/>.
	/// </remarks>
	[Flags]
	public enum WindowFlags : ulong
	{
		/// <summary>Represents no flags.</summary>
		None = 0,

		/// <summary>The window is in fullscreen mode.</summary>
		Fullscreen = 0x1,

		/// <summary>The window is usable with an OpenGL context.</summary>
		OpenGL = 0x2,

		/// <summary>The window is currently occluded.</summary>
		Occluded = 0x4,

		/// <summary>The window is currently hidden.</summary>
		/// <remarks>A hidden window is not displayed in the taskbar or the window list.</remarks>
		Hidden = 0x8,

		/// <summary>The window doesn't have any window decorations.</summary>
		Borderless = 0x10,

		/// <summary>The window can be resized.</summary>
		/// <remarks>
		/// SDL will constrain resizable windows to the dimensions recommended by the compositor to fit it within the
		/// usable desktop space, although some compositors will do this automatically without intervention as well.
		/// </remarks>
		Resizable = 0x20,

		/// <summary>The window is currently minimized.</summary>
		/// <remarks>A minimized window is invisible, but it still appears in the taskbar and the window list.</remarks>
		Minimized = 0x40,

		/// <summary>The window is currently maximized.</summary>
		Maximized = 0x80,

		/// <summary>The window has grabbed mouse input.</summary>
		MouseGrabbed = 0x100,

		/// <summary>The window has input (keyboard) focus.</summary>
		InputFocus = 0x200,

		/// <summary>The window has mouse focus.</summary>
		MouseFocus = 0x400,

		/// <summary>The window was not created by SDL.</summary>
		External = 0x800,

		/// <summary>The window is modal.</summary>
		Modal = 0x1000,

		/// <summary>The window uses a high pixel density back buffer if possible.</summary>
		HighPixelDensity = 0x2000,

		/// <summary>The window has the mouse captured, unrelated to <see cref="MouseGrabbed"/>.</summary>
		/// <remarks>Okay but if it's unrelated then wtf is the difference between the two.</remarks>
		MouseCapture = 0x4000,

		/// <summary>The window has relative mouse mode enabled.</summary>
		MouseRelativeMode = 0x8000,

		/// <summary>The window should always be above others.</summary>
		AlwaysOnTop = 0x10000,

		/// <summary>The window should be created as a utility window.</summary>
		/// <remarks>A utility window does not appear in the taskbar or the window list.</remarks>
		Utility = 0x20000,

		/// <summary>The window should be treated as a tooltip window.</summary>
		/// <remarks>
		/// A tooltip windows does not appear in the taskbar or the window list, it also 
		/// requires a parent window, and it does not receive mouse or keyboard focus.
		/// </remarks>
		Tooltip = 0x40000,

		/// <summary>The window should be treated as a popup window.</summary>
		/// <remarks>A popup window requires a parent window.</remarks>
		PopupMenu = 0x80000,

		/// <summary>The window has grabbed keyboard focus.</summary>
		KeyboardGrabbed = 0x100000,

		/// <summary>The window is in fill-document mode.</summary>
		/// <remarks>Available since SDL 3.4.0, and only in Emscripten.</remarks>
		FillDocument = 0x200000,

		/// <summary>The window is transparent to mouse input.</summary>
		/// <remarks>Available since SDL 3.6.0.</remarks>
		SDL_WINDOW_MOUSE_PASSTHROUGH = 0x400000,

		/// <summary>The window is usable for a Vulkan surface.</summary>
		Vulkan = 0x10000000,

		/// <summary>The window is usable for a Metal view.</summary>
		Metal = 0x20000000,

		/// <summary>The window has a transparent buffer.</summary>
		Transparent = 0x40000000,

		/// <summary>The window should not be focusable.</summary>
		NotFocusable = 0x80000000,
	}
	#endregion
}
