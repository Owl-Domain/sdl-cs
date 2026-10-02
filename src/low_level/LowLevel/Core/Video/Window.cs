namespace OwlDomain.SDL3.LowLevel;

unsafe partial class SDL
{
	#region Create window functions
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLWindow CreateWindow(byte* title, int width, int height, WindowFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLWindow CreateWindow(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindow", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLWindow CreateWindow(string title, int width, int height, WindowFlags flags);
	#endregion

	#region Create window & renderer functions
	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(byte* title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(byte* title, int width, int height, WindowFlags flags, out SDLWindow window, out SDLRenderer renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(ReadOnlySpan<byte> title, int width, int height, WindowFlags flags, out SDLWindow window, out SDLRenderer renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(string title, int width, int height, WindowFlags flags, out void* window, out void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateWindowAndRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CreateWindowAndRenderer(string title, int width, int height, WindowFlags flags, out SDLWindow window, out SDLRenderer renderer);
	#endregion

	#region Destroy window functions
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyWindow(void* window);

	[LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyWindow(SDLWindow window);
	#endregion
}
