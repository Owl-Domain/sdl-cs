namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Init functions
	[LibraryImport(LibName, EntryPoint = "SDL_Init")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool Init(InitFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_InitSubSystem")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool InitSubSystem(InitFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_WasInit")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial InitFlags WasInit(InitFlags flags);
	public static InitFlags WasInit() => WasInit(InitFlags.None);

	[LibraryImport(LibName, EntryPoint = "SDL_QuitSubSystem")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void QuitSubSystem(InitFlags flags);

	[LibraryImport(LibName, EntryPoint = "SDL_Quit")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void Quit();
	#endregion

	#region Metadata functions
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadata")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadata(byte* name, byte* version, byte* identifier);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadata")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadata(ReadOnlySpan<byte> name, ReadOnlySpan<byte> version, ReadOnlySpan<byte> identifier);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadata", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadata(string? name, string? version, string? identifier);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(byte* name, byte* value);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(byte* name, ReadOnlySpan<byte> value);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(byte* name, string? value);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(string name, byte* value);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(string name, ReadOnlySpan<byte> value);

	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(string name, string? value);
	#endregion
}
