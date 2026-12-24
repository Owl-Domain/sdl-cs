namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary></summary>
	public static partial class Display
	{
		#region Nested types
		/// <summary>
		/// Contains the known properties that can be used to get more information about an SDL display.
		/// </summary>
		public static class Properties
		{
			#region Constants
			private const string Prefix = "SDL.display.";

			/// <summary><see langword="true"/> if the display has HDR headroom above the SDR white point.</summary>
			/// <remarks>
			/// This is for informational and diagnostic purposes only, as not
			/// all platforms provide this information at the display level.<br/>
			/// <br/>
			/// This is a <see cref="PropertyType.Boolean"/> property.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_DISPLAY_HDR_ENABLED_BOOLEAN</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_DISPLAY_HDR_ENABLED_BOOLEAN"/>.
			/// </remarks>
			public const string HdrEnabled = Prefix + "HDR_enabled";

			/// <summary>The <c>panel orientation</c> property for the display in degrees of clockwise rotation.</summary>
			/// <remarks>
			/// Note that this is provided only as a hint, and the application is responsible for any
			/// coordinate transformations needed to conform to the requested display orientation.<br/>
			/// <br/>
			/// This is a <see cref="PropertyType.Number"/> property, and it is only available on KMS/DRM systems.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_DISPLAY_KMSDRM_PANEL_ORIENTATION_NUMBER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_DISPLAY_KMSDRM_PANEL_ORIENTATION_NUMBER"/>.
			/// </remarks>
			public const string KmsDrmPanelOrientation = Prefix + "KMSDRM.panel_orientation";

			/// <summary>The <c>wl_output</c> associated with the display.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property, and it is only available on Wayland systems.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_DISPLAY_WAYLAND_WL_OUTPUT_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_DISPLAY_WAYLAND_WL_OUTPUT_POINTER"/>.
			/// </remarks>
			public const string WaylandWlOutput = Prefix + "wayland.wl_output";

			/// <summary>The monitor handle (<c>HMONITOR</c>) associated with the display.</summary>
			/// <remarks>
			/// This is a <see cref="PropertyType.Pointer"/> property, and it is only available on Windows systems.<br/>
			/// <br/>
			/// It is available since SDL 3.2.0 as <c>SDL_PROP_DISPLAY_WINDOWS_HMONITOR_POINTER</c>.<br/>
			/// <br/>
			/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PROP_DISPLAY_WINDOWS_HMONITOR_POINTER"/>.
			/// </remarks>
			public const string WindowsHMonitor = Prefix + "windows.hmonitor";
			#endregion
		}
		#endregion
	}
	#endregion
}
