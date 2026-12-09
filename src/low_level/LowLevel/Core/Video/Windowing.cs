namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Create window functions
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(byte* title, int width, int height, WindowFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window CreateWindow(string title, int width, int height, WindowFlags flags);
	#endregion

	#region Create window & renderer functions
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(byte* title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(byte* title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(string title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(string title, int width, int height, WindowFlags flags, out Window window, out Renderer renderer);
	#endregion

	#region Get window id functions
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial WindowId GetWindowId(void* window);

	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial WindowId GetWindowId(Window window);
	#endregion

	#region Get window from id functions
	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowFromID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window GetWindowFromId(uint id);

	[LibraryImport(LibName, EntryPoint = "SDL_GetWindowFromID")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Window GetWindowFromId(WindowId id);
	#endregion

	#region Destroy window functions
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyWindow(void* window);

	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyWindow(Window window);
	#endregion
}
