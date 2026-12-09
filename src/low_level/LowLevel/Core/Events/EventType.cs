namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the type of an SDL3 event.
	/// </summary>
	public enum EventType : uint
	{
		/// <summary>No event in particular.</summary>
		/// <remarks>This can be used to check if the <see cref="Event"/> value is empty.</remarks>
		Invalid = 0,

		#region Application events
		/// <summary>User requested quit.</summary>
		Quit = 0x100,

		/// <summary>The application is being terminated by the OS.</summary>
		/// <remarks>
		/// This event has special meaning on iOS and Android.
		/// <br/>
		/// This event must be handled in a callback set with <c>SDL_AddEventWatch()</c>.
		/// </remarks>
		Terminating,

		/// <summary>The application is low on memory, free memory if possible.</summary>
		/// <remarks>
		/// This event has special meaning on iOS and Android.
		/// <br/>
		/// This event must be handled in a callback set with <c>SDL_AddEventWatch()</c>.
		/// </remarks>
		LowMemory,

		/// <summary>The application is about to enter the background.</summary>
		/// <remarks>
		/// This event has special meaning on iOS and Android.
		/// <br/>
		/// This event must be handled in a callback set with <c>SDL_AddEventWatch()</c>.
		/// </remarks>
		WillEnterBackground,

		/// <summary>The application did enter the background and may not get any CPU access for some time.</summary>
		/// <remarks>
		/// This event has special meaning on iOS and Android.
		/// <br/>
		/// This event must be handled in a callback set with <c>SDL_AddEventWatch()</c>.
		/// </remarks>
		DidEnterBackground,

		/// <summary>The application is about to enter the foreground.</summary>
		/// <remarks>
		/// This event has special meaning on iOS and Android.
		/// <br/>
		/// This event must be handled in a callback set with <c>SDL_AddEventWatch()</c>.
		/// </remarks>
		WillEnterForeground,

		/// <summary>The application is now interactive.</summary>
		/// <remarks>
		/// This event has special meaning on iOS and Android.
		/// <br/>
		/// This event must be handled in a callback set with <c>SDL_AddEventWatch()</c>.
		/// </remarks>
		DidEnterForeground,

		/// <summary>The user's locale preferences have changed.</summary>
		LocaleChanged,

		/// <summary>The system theme changed.</summary>
		SystemThemeChanged,
		#endregion

		#region Display events
		/// <summary>Display orientation has changed to <see cref="DisplayEvent.Data1"/>.</summary>
		DisplayOrientation = 0x151,
		#endregion

		#region Window events
		WindowShown = 0x202,
		WindowHidden,
		WindowExposed,
		WindowMoved,
		WindowResized,
		WindowPixelSizeChanged,
		WindowMetalViewResized,
		WindowMinimized,
		WindowMaximized,
		WindowRestored,
		WindowMouseEnter,
		WindowMouseLeave,
		WindowFocusGained,
		WindowFocusLost,
		WindowCloseRequested,
		#endregion

		#region Keyboard events
		KeyDown = 0x300,
		KeyUp,
		TextEditing,
		TextInput,
		#endregion

		#region Mouse events
		MouseMotion = 0x400,
		MouseButtonDown,
		MouseButtonUp,
		MouseWheel,
		#endregion

		#region Render events
		RenderTargetsReset = 0x2000,
		RenderDeviceReset,
		RenderDeviceLost
		#endregion
	}
	#endregion
}

