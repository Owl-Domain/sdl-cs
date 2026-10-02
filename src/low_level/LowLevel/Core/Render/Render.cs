namespace OwlDomain.SDL3.LowLevel;

unsafe partial class SDL
{
	#region Create renderer functions
	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLRenderer CreateRenderer(void* window, byte* name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLRenderer CreateRenderer(void* window, ReadOnlySpan<byte> name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLRenderer CreateRenderer(void* window, string? name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLRenderer CreateRenderer(SDLWindow window, byte* name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLRenderer CreateRenderer(SDLWindow window, ReadOnlySpan<byte> name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial SDLRenderer CreateRenderer(SDLWindow window, string? name);
	#endregion

	#region Destroy renderer
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyRenderer(void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_DestroyRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyRenderer(SDLRenderer renderer);
	#endregion

	#region Functions
	[LibraryImport(LibName, EntryPoint = "SDL_RenderPresent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool RenderPresent(void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_RenderPresent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool RenderPresent(SDLRenderer renderer);
	#endregion
}
