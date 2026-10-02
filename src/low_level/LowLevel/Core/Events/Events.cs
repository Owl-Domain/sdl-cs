namespace OwlDomain.SDL3.LowLevel;

partial class SDL
{
	#region Functions
	[LibraryImport(LibName, EntryPoint = "SDL_PollEvent")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool PollEvent(out SDLEvent @event);
	#endregion
}
