namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Create renderer functions
	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(void* window, byte* name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(void* window, ReadOnlySpan<byte> name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(void* window, string? name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(Window window, byte* name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(Window window, ReadOnlySpan<byte> name);

	[LibraryImport(LibName, EntryPoint = "SDL_CreateRenderer", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial Renderer CreateRenderer(Window window, string? name);
	#endregion

	#region Destroy renderer
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyRenderer(void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_DestroyRenderer")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyRenderer(Renderer renderer);
	#endregion

	#region Functions
	[LibraryImport(LibName, EntryPoint = "SDL_RenderPresent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool RenderPresent(void* renderer);

	[LibraryImport(LibName, EntryPoint = "SDL_RenderPresent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool RenderPresent(Renderer renderer);
	#endregion
}
