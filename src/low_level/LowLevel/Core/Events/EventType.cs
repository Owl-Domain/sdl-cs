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

		/// <summary>The first event in the <see langword="enum"/> for application event types.</summary>
		ApplicationFirst = Quit,

		/// <summary>The last event in the <see langword="enum"/> for application event types.</summary>
		ApplicationLast = SystemThemeChanged,
		#endregion

		#region Display events
		/// <summary>Display orientation has changed to <see cref="DisplayEvent.Data1"/>.</summary>
		DisplayOrientation = 0x151,

		/// <summary>A display has been added to the system.</summary>
		DisplayAdded,

		/// <summary>A display has been removed from the system.</summary>
		DisplayRemoved,

		/// <summary>A display has changed position.</summary>
		DisplayMoved,

		/// <summary>A display has changed its desktop mode.</summary>
		DisplayDesktopModeChanged,

		/// <summary>A display has changed its current mode.</summary>
		DisplayCurrentModeChanged,

		/// <summary>A display has changed its content scale.</summary>
		DisplayContentScaleChanged,

		/// <summary>A display has changed its usable bounds.</summary>
		DisplayUsableBoundsChanged,

		/// <summary>The first event in the <see langword="enum"/> for display event types.</summary>
		DisplayFirst = DisplayOrientation,

		/// <summary>The last event in the <see langword="enum"/> for display event types.</summary>
		DisplayLast = DisplayUsableBoundsChanged,
		#endregion

		#region Window events
		/// <summary>A window has been shown.</summary>
		WindowShown = 0x202,

		/// <summary>A window has been hidden.</summary>
		WindowHidden,

		/// <summary>A window has been exposed and should be redrawn (can be redrawn directly from the event watchers for this event).</summary>
		/// <remarks>
		/// <see cref="WindowEvent.Data1"/> meaning:
		/// <list type="bullet">
		/// <item><c>1</c> for live resize expose events. (Can use <see cref="WindowEvent.IsLiveResizeExpose"/> to check for this).</item>
		/// <item><c>0</c> otherwise.</item>
		/// </list>
		/// </remarks>
		WindowExposed,

		/// <summary>A window has been removed.</summary>
		/// <remarks>
		/// The <see cref="WindowEvent.Data1"/> and <see cref="WindowEvent.Data2"/> values are equal to the new X/Y position.
		/// <br/>
		/// <see cref="WindowEvent.Position"/> can also be used to get the new position.
		/// </remarks>
		WindowMoved,

		/// <summary>A window has been resized.</summary>
		/// <remarks>
		/// The <see cref="WindowEvent.Data1"/> and <see cref="WindowEvent.Data2"/> values are equal to the new width/height.
		/// <br/>
		/// <see cref="WindowEvent.Size"/> can also be used to get the new size.
		/// </remarks>
		WindowResized,

		/// <summary>A window's pixel size has changed.</summary>
		/// <remarks>
		/// The <see cref="WindowEvent.Data1"/> and <see cref="WindowEvent.Data2"/> values are equal to the new width/height.
		/// <br/>
		/// <see cref="WindowEvent.PixelSize"/> can also be used to get the new pixel size.
		/// </remarks>
		WindowPixelSizeChanged,

		/// <summary>The pixel size of a Metal view associated with the window has changed.</summary>
		WindowMetalViewResized,

		/// <summary>A window has been minimized.</summary>
		WindowMinimized,

		/// <summary>A window has been maximized.</summary>
		WindowMaximized,

		/// <summary>A window has been restored to its normal size and position.</summary>
		WindowRestored,

		/// <summary>A window has gained mouse focus.</summary>
		WindowMouseEnter,

		/// <summary>A window has lost its mouse focus.</summary>
		WindowMouseLeave,

		/// <summary>A window has gained keyboard focus.</summary>
		WindowFocusGained,

		/// <summary>A window has lost its keyboard focus.</summary>
		WindowFocusLost,

		/// <summary>The window manager requested that the window should be closed.</summary>
		WindowCloseRequested,

		/// <summary>A window had a hit test that wasn't <c>SDL_HITTEST_NORMAL</c>.</summary>
		/// <remarks>TODO: Figure out what <c>SDL_HITTEST_NORMAL</c> is.</remarks>
		WindowHitTest,

		/// <summary>A window's ICC profile has changed.</summary>
		WindowIccProfileChanged,

		/// <summary>A window has been moved to a different display.</summary>
		/// <remarks>
		/// <see cref="WindowEvent.Data1"/> marks the id of the display that the window moved to.
		/// <br/>
		/// <see cref="WindowEvent.DisplayId"/> can also be used to obtain the display id.
		/// </remarks>
		WindowDisplayChanged,

		/// <summary>A window's display scale has been changed.</summary>
		WindowDisplayScaleChanged,

		/// <summary>A window's safe area has been changed.</summary>
		WindowSafeAreaChanged,

		/// <summary>A window has been occluded.</summary>
		WindowOccluded,

		/// <summary>A window has entered the fullscreen mode.</summary>
		WindowEnterFullscreen,

		/// <summary>A window has left the fullscreen mode.</summary>
		WindowLeaveFullscreen,

		/// <summary>THe window with the <see cref="WindowEvent.WindowId"/> has been destroyed.</summary>
		/// <remarks>
		/// If this event is being read from inside an event watcher, then the window handle is still valid and can be used to access any properties related to the window.
		/// </remarks>
		WindowDestroyed,

		/// <summary>A window's HDR properties have changed.</summary>
		WindowHdrStateChanged,

		/// <summary>A window's settings have changed.</summary>
		/// <remarks>Available since SDL 3.6.0 and only on visionOS.</remarks>
		WindowSettingsChanged,

		/// <summary>The first event in the <see langword="enum"/> for window event types.</summary>
		WindowFirst = WindowShown,

		/// <summary>The last event in the <see langword="enum"/> for window event types.</summary>
		WindowLast = WindowSettingsChanged,
		#endregion
	}
	#endregion
}

/// <summary>
/// Contains various extensions related to the <see cref="SDL.EventType"/>.
/// </summary>
public static class EventTypeExtensions
{
	extension(SDL.EventType type)
	{
		#region Properties
		/// <summary>Whether the event type represents a display event.</summary>
		public bool IsForDisplay => type >= SDL.EventType.DisplayFirst && type <= SDL.EventType.DisplayLast;

		/// <summary>Whether the event type represents a window event.</summary>
		public bool IsForWindow => type >= SDL.EventType.WindowFirst && type <= SDL.EventType.WindowLast;
		#endregion
	}
}
