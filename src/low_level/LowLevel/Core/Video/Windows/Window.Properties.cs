namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	partial struct Window
	{
		#region Nested types
		/// <summary>
		/// Contains the known properties that can be used to customize a <see cref="Window"/>.
		/// </summary>
		public static class Properties
		{
			#region Constants
			private const string Prefix = "SDL.window.create.";

			/// <summary>Whether the window should always be on top, see <see cref="WindowFlags.AlwaysOnTop"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_ALWAYS_ON_TOP_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_ALWAYS_ON_TOP_BOOLEAN"/>.
			/// </remarks>
			public const string AlwaysOnTop = Prefix + "always_on_top";

			/// <summary>Whether the window shouldn't have any window decorations, see <see cref="WindowFlags.Borderless"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_BORDERLESS_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_BORDERLESS_BOOLEAN"/>.
			/// </remarks>
			public const string Borderless = Prefix + "borderless";

			/// <summary>
			/// Whether the <see cref="WindowFlags.Tooltip"/> and <see cref="WindowFlags.PopupMenu"/> window types should be automatically
			/// constrained to be entirely within display bounds (default), <see langword="false"/> if no constraints on the position are desired.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_CONSTRAIN_POPUP_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_CONSTRAIN_POPUP_BOOLEAN"/>.
			/// </remarks>
			public const string ConstrainPopup = Prefix + "constrain_popup";

			/// <summary>Whether the window will be used with an externally managed graphics context.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_EXTERNAL_GRAPHICS_CONTEXT_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_EXTERNAL_GRAPHICS_CONTEXT_BOOLEAN"/>.
			/// </remarks>
			public const string ExternalGraphicsContext = Prefix + "external_graphics_context";

			/// <summary>Whether the window should accept keyboard input (defaults to <see langword="true"/>), see <see cref="WindowFlags.NotFocusable"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_FOCUSABLE_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_FOCUSABLE_BOOLEAN"/>.
			/// </remarks>
			public const string Focusable = Prefix + "focusable";

			/// <summary>Whether the window should start in fullscreen mode at desktop resolution, see <see cref="WindowFlags.Fullscreen"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_FULLSCREEN_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_FULLSCREEN_BOOLEAN"/>.
			/// </remarks>
			public const string Fullscreen = Prefix + "fullscreen";

			/// <summary>The height of the window.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Number"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_HEIGHT_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_HEIGHT_NUMBER"/>.
			/// </remarks>
			public const string Height = Prefix + "height";

			/// <summary>I don't know, missing from documentation, but exists in the header file.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Number"/> property, probably a <see cref="WindowFlags"/> value.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_FLAGS_NUMBER</c>.
			/// </remarks>
			public const string Flags = Prefix + "flags";

			/// <summary>Whether the window should start by being hidden, see <see cref="WindowFlags.Hidden"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_HIDDEN_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_HIDDEN_BOOLEAN"/>.
			/// </remarks>
			public const string Hidden = Prefix + "hidden";

			/// <summary>Whether the window should use a high pixel density buffer if possible, see <see cref="WindowFlags.HighPixelDensity"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_HIGH_PIXEL_DENSITY_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_HIGH_PIXEL_DENSITY_BOOLEAN"/>.
			/// </remarks>
			public const string HighPixelDensity = Prefix + "high_pixel_density";

			/// <summary>Whether the window should start by being maximized, see <see cref="WindowFlags.Maximized"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_MAXIMIZED_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_MAXIMIZED_BOOLEAN"/>.
			/// </remarks>
			public const string Maximized = Prefix + "maximized";

			/// <summary>Whether the window is a popup menu, see <see cref="WindowFlags.PopupMenu"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_MENU_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_MENU_BOOLEAN"/>.
			/// </remarks>
			public const string Menu = Prefix + "menu";

			/// <summary>Whether the window will be used for Metal rendering, see <see cref="WindowFlags.Metal"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_METAL_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_METAL_BOOLEAN"/>.
			/// </remarks>
			public const string Metal = Prefix + "metal";

			/// <summary>Whether the window should start by being minimized, see <see cref="WindowFlags.Minimized"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_MINIMIZED_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_MINIMIZED_BOOLEAN"/>.
			/// </remarks>
			public const string Minimized = Prefix + "minimized";

			/// <summary>Whether the window is modal to its parent, see <see cref="WindowFlags.Modal"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_MODAL_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_MODAL_BOOLEAN"/>.
			/// </remarks>
			public const string Modal = Prefix + "modal";

			/// <summary>Whether the window starts with grabbed with grabbed mouse focus, see <see cref="WindowFlags.MouseGrabbed"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_MOUSE_GRABBED_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_MOUSE_GRABBED_BOOLEAN"/>.
			/// </remarks>
			public const string MouseGrabbed = Prefix + "mouse_grabbed";

			/// <summary>Whether the window should be transparent to mouse input, see <see cref="WindowFlags.MousePassthrough"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.6.0 as <c>SDL_PROP_WINDOW_CREATE_MOUSE_PASSTHROUGH_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_MOUSE_PASSTHROUGH_BOOLEAN"/>.
			/// </remarks>
			public const string MousePassthrough = Prefix + "mouse_passthrough";

			/// <summary>Whether the window will be used with OpenGL rendering, see <see cref="WindowFlags.OpenGL"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_OPENGL_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_OPENGL_BOOLEAN"/>.
			/// </remarks>
			public const string OpenGL = Prefix + "opengl";

			/// <summary>
			/// A <see cref="Window"/> that will be the parent of this window.
			/// Required for <see cref="Tooltip"/>, <see cref="Menu"/> and <see cref="Modal"/> properties.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_PARENT_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_PARENT_POINTER"/>.
			/// </remarks>
			public const string Parent = Prefix + "parent";

			/// <summary>Whether the window should be resizable, see <see cref="WindowFlags.Resizable"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_RESIZABLE_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_RESIZABLE_BOOLEAN"/>.
			/// </remarks>
			public const string Resizable = Prefix + "resizable";

			/// <summary>The title of the window.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.String"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_TITLE_STRING</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_TITLE_STRING"/>.
			/// </remarks>
			public const string Title = Prefix + "title";

			/// <summary>Whether the window should be transparent in the areas with an alpha value of <c>0</c>, see <see cref="WindowFlags.Transparent"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_TRANSPARENT_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_TRANSPARENT_BOOLEAN"/>.
			/// </remarks>
			public const string Transparent = Prefix + "transparent";

			/// <summary>Whether the window is a tooltip window, see <see cref="WindowFlags.Tooltip"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_TOOLTIP_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_TOOLTIP_BOOLEAN"/>.
			/// </remarks>
			public const string Tooltip = Prefix + "tooltip";

			/// <summary>Whether the window is a utility window, see <see cref="WindowFlags.Utility"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_UTILITY_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_UTILITY_BOOLEAN"/>.
			/// </remarks>
			public const string Utility = Prefix + "utility";

			/// <summary>Whether the window will be used with Vulkan rendering, see <see cref="WindowFlags.Vulkan"/>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_VULKAN_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_VULKAN_BOOLEAN"/>.
			/// </remarks>
			public const string Vulkan = Prefix + "vulkan";

			/// <summary>The width of the window.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Number"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WIDTH_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WIDTH_NUMBER"/>.
			/// </remarks>
			public const string Width = Prefix + "width";

			/// <summary>The x position of the window, see <see cref="Centered"/> and <see cref="UndefinedPosition"/>.</summary>
			/// <remarks>
			/// For <see cref="WindowFlags.Tooltip"/> and <see cref="WindowFlags.PopupMenu"/> windows this is relative to the parent window.<br/>
			/// <br/>
			/// This is a <see cref="PropertyType.Number"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_X_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_X_NUMBER"/>.
			/// </remarks>
			public const string X = Prefix + "x";

			/// <summary>The y position of the window, see <see cref="Centered"/> and <see cref="UndefinedPosition"/>.</summary>
			/// <remarks>
			/// For <see cref="WindowFlags.Tooltip"/> and <see cref="WindowFlags.PopupMenu"/> windows this is relative to the parent window.<br/>
			/// <br/>
			/// This is a <see cref="PropertyType.Number"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_Y_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_Y_NUMBER"/>.
			/// </remarks>
			public const string Y = Prefix + "y";
			#endregion

			#region MacOS properties
			/// <summary>The (<c>__unsafe_unretained</c>) NSWindow associated with the window, if you want to wrap an existing window.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_COCOA_WINDOW_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_COCOA_WINDOW_POINTER"/>.
			/// </remarks>
			public const string CocoaWindow = Prefix + "cocoa.window";

			/// <summary>The (<c>__unsafe_unretained</c>) NSView associated with the window, defaults to <c>[window contentView]</c>.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_COCOA_VIEW_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_COCOA_VIEW_POINTER"/>.
			/// </remarks>
			public const string CocoaView = Prefix + "cocoa.view";
			#endregion

			#region iOS, tvOS, and visionOS properties
			/// <summary>The (<c>__unsafe_unretained</c>) UIWindowScene associated with the window, defaults to the active window scene.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WINDOWSCENE_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WINDOWSCENE_POINTER"/>.
			/// </remarks>
			public const string WindowScene = Prefix + "uikit.windowscene";
			#endregion

			#region Wayland properties
			/// <summary>
			/// Whether the application wants to use the Wayland surface for a custom role and does not want it attached to an XDG toplevel window.
			/// See <see href="https://wiki.libsdl.org/SDL3/README-wayland">README-wayland</see> for more information on using custom surfaces.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WAYLAND_SURFACE_ROLE_CUSTOM_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WAYLAND_SURFACE_ROLE_CUSTOM_BOOLEAN"/>.
			/// </remarks>
			public const string WaylandSurfaceRoleCustom = Prefix + "wayland.surface_role_custom";

			/// <summary>
			/// Whether the application wants an associated <c>wl_egl_window</c> object to be created and attached to the window,
			/// even if the window does not have the <see cref="OpenGL"/> property or the <see cref="WindowFlags.OpenGL"/> flag set.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WAYLAND_CREATE_EGL_WINDOW_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WAYLAND_CREATE_EGL_WINDOW_BOOLEAN"/>.
			/// </remarks>
			public const string WaylandCreateEglWindow = Prefix + "wayland.create_egl_window";

			/// <summary>
			/// A string used as a stable identifier for top level windows for the purpose of allowing the compositor to save/restore
			/// their state between runs. This should be human readable, but not translated, and must be unique for each individual window.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.String"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.6.0 as <c>SDL_PROP_WINDOW_CREATE_WAYLAND_WINDOW_ID_STRING</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WAYLAND_WINDOW_ID_STRING"/>.
			/// </remarks>
			public const string WaylandWindowId = Prefix + "wayland.window_id";

			/// <summary>
			/// The <c>wl_surface</c> associated with the window, if you want to wrap an existing window.
			/// See <see href="https://wiki.libsdl.org/SDL3/README-wayland">README-wayland</see> for more information.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WAYLAND_WL_SURFACE_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WAYLAND_WL_SURFACE_POINTER"/>.
			/// </remarks>
			public const string WaylandWlSurface = Prefix + "wayland.wl_surface";

			/// <summary>
			/// Whether the application wants to enable custom border inset window properties.
			/// See <see href="https://wiki.libsdl.org/SDL3/README-wayland">README-wayland</see> for more information.
			/// </summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.6.0 as <c>SDL_PROP_WINDOW_CREATE_WAYLAND_ENABLE_INSETS_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WAYLAND_ENABLE_INSETS_BOOLEAN"/>.
			/// </remarks>
			public const string WaylandEnableInsets = Prefix + "wayland.enable_insets";
			#endregion

			#region Windows properties
			/// <summary>the HWND associated with the window, if you want to wrap an existing window.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WIN32_HWND_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WIN32_HWND_POINTER"/>.
			/// </remarks>
			public const string Win32Handle = Prefix + "win32.hwnd";

			/// <summary>Optional, another window to share the pixel format with, useful for OpenGL windows.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_WIN32_PIXEL_FORMAT_HWND_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WIN32_PIXEL_FORMAT_HWND_POINTER"/>.
			/// </remarks>
			public const string Win32PixelFormatHandle = Prefix + "win32.pixel_format_hwnd";

			/// <summary>The window style (<c>WS_EX_*</c>) flags to use instead of the defaults.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Number"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.6.0 as <c>SDL_PROP_WINDOW_CREATE_WIN32_STYLE_EX_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_WIN32_STYLE_EX_NUMBER"/>.
			/// </remarks>
			public const string Win32StyleEx = Prefix + "win32.style_ex";
			#endregion

			#region X11 properties
			/// <summary>The X11 Window associated with the window, if you want to wrap an existing window.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Number"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_X11_WINDOW_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_X11_WINDOW_NUMBER"/>.
			/// </remarks>
			public const string X11Window = Prefix + "x11.window";
			#endregion

			#region Emscripten properties
			/// <summary>The id given to the canvas element.</summary>
			/// <remarks>
			/// This should start with a <c>#</c> sign.<br/>
			/// <br/>
			/// This is a <see cref="PropertyType.String"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_EMSCRIPTEN_CANVAS_ID_STRING</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_EMSCRIPTEN_CANVAS_ID_STRING"/>.
			/// </remarks>
			public const string EmscriptenCanvasId = Prefix + "emscripten.canvas_id";

			/// <summary>Overrides the binding element for keyboard inputs for this canvas.</summary>
			/// <remarks>
			/// The variable can be one of:
			/// <list type="bullet">
			/// <item><c>#window</c>: The javascript window object (this is the default).</item>
			/// <item><c>#document</c>: The javascript document object.</item>
			/// <item><c>#screen</c>: The javascript <c>window.screen</c> object.</item>
			/// <item><c>#canvas</c>: The WebGL canvas element.</item>
			/// <item><c>#none</c>: Don't bind anything at all.</item>
			/// <item>
			/// Any other string without a leading <c>#</c> sign applies to the element on the page with that ID.
			/// Windows with the <see cref="Tooltip"/> and <see cref="Menu"/> properties are popup
			/// windows and have the behaviors and guidelines outlined in CreateWindowPopup.
			/// </item>
			/// </list>
			/// <br/>
			/// This is a <see cref="PropertyType.String"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_WINDOW_CREATE_EMSCRIPTEN_KEYBOARD_ELEMENT_STRING</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_EMSCRIPTEN_KEYBOARD_ELEMENT_STRING"/>.
			/// </remarks>
			public const string EmscriptenKeyboardElement = Prefix + "emscripten.keyboard_element"; // Todo(Nightowl): CreateWindowPopup doesn't exist yet, but it will;
			#endregion

			#region visionOS properties
			/// <summary>The settings of the window in JSON format.</summary>
			/// <remarks>
			/// If this isn't set, the window will have standard UIKit behavior.
			/// If this is set to an empty string or a valid setting string then the window is created with enhanced features allowing curved display.
			/// The curvature in the settings is defined as a radius in millimeters.
			/// A common value for a gaming monitor is <c>1000</c> and a setting string for that would be <c>{"curvatureRadius":1000}</c>.
			/// <br/>
			/// This is a <see cref="PropertyType.String"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.6.0 as <c>SDL_PROP_WINDOW_CREATE_VISIONOS_SETTINGS_STRING</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_WINDOW_CREATE_VISIONOS_SETTINGS_STRING"/>.
			/// </remarks>
			public const string VisionOsSettings = Prefix + "visionos.settings";
			#endregion
		}
		#endregion
	}
	#endregion
}
