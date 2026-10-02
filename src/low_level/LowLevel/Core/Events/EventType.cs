namespace OwlDomain.SDL3.LowLevel;

public enum EventType : uint
{
	#region Application events
	Quit = 0x100,
	Terminating,
	LowMemory,
	WillEnterBackground,
	DidEnterBackground,
	WillEnterForeground,
	DidEnterForeground,
	LocaleChanged,
	SystemThemeChanged,
	#endregion

	#region Display events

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
