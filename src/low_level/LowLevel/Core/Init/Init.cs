namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Init functions
	/// <summary>Initializes the SDL library.</summary>
	/// <param name="flags">The subsystem initialization flags.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError()"/> for more information.</returns>
	/// <remarks>
	/// Interchangeable with <see cref="InitSubSystem(InitFlags)"/>.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_Init</c>, and it should only be called from the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Init"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_Init")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool Init(InitFlags flags);

	/// <summary>Initializes the SDL library.</summary>
	/// <param name="flags">The subsystem initialization flags.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError()"/> for more information.</returns>
	/// <remarks>
	/// Interchangeable with <see cref="Init(InitFlags)"/>.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_InitSubSystem</c>, and it should only be called from the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_InitSubSystem"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_InitSubSystem")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool InitSubSystem(InitFlags flags);

	/// <summary>Gets a mask of the initialization state of the specified subsystems.</summary>
	/// <param name="flags">The subsystems to check, if <see cref="InitFlags.None"/> then all of the subsystems will be checked.</param>
	/// <returns>The mask representing the initialization state of the specific subsystems.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_WasInit</c>, and it should only be called from the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WasInit"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_WasInit")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial InitFlags WasInit(InitFlags flags);

	/// <summary>Shuts down the specified subsystems.</summary>
	/// <param name="flags">The flags indicating which subsystems to shut down.</param>
	/// <remarks>
	/// <see cref="Quit"/> must still be called even if every subsystem has been shut down.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_QuitSubSystem</c>, and it should only be called from the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_QuitSubSystem"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_QuitSubSystem")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void QuitSubSystem(InitFlags flags);

	/// <summary>Cleans up all of the initialized subsystems, you should still call this even if you have manually shut down every subsystem.</summary>
	/// <remarks>
	/// This function can safely be called even in the case of errors during initialization.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_Quit</c>, and it should only be called from the main thread.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Quit"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_Quit")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void Quit();
	#endregion

	#region Set app metadata functions
	/// <summary>Specifies basic metadata about the app.</summary>
	/// <param name="name">The app's name, see <see cref="AppMetadata.Name"/> for more info.</param>
	/// <param name="version">The app's version, see <see cref="AppMetadata.Version"/> for more info.</param>
	/// <param name="identifier">The app's unique id, see <see cref="AppMetadata.Identifier"/> for more info.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError()"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetAppMetadata</c>, and it is thread safe, but it should be called before <see cref="Init"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetAppMetadata"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadata")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadata(byte* name, byte* version, byte* identifier);

	/// <inheritdoc cref="SetAppMetadata(byte*, byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadata")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadata(ReadOnlySpan<byte> name, ReadOnlySpan<byte> version, ReadOnlySpan<byte> identifier);

	/// <inheritdoc cref="SetAppMetadata(byte*, byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadata", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadata(string? name, string? version, string? identifier);
	#endregion

	#region Set app metadata property functions
	/// <summary>Specifies metadata about your app through different properties.</summary>
	/// <param name="name">The name of the property, see <see cref="AppMetadata"/> for known properties.</param>
	/// <param name="value">The value to set the property to, <see langword="null"/> to remove the property</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError()"/> for more information.</returns>
	/// <remarks>
	/// <see cref="GetAppMetadataProperty(byte*)"/> can be used to read back the property value.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetAppMetadataProperty</c>, and it is thread safe, but it should be called before <see cref="Init"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetAppMetadataProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(byte* name, byte* value);

	/// <inheritdoc cref="SetAppMetadataProperty(byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(byte* name, ReadOnlySpan<byte> value);

	/// <inheritdoc cref="SetAppMetadataProperty(byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(byte* name, string? value);

	/// <inheritdoc cref="SetAppMetadataProperty(byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(string name, byte* value);

	/// <inheritdoc cref="SetAppMetadataProperty(byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(string name, ReadOnlySpan<byte> value);

	/// <inheritdoc cref="SetAppMetadataProperty(byte*, byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_SetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetAppMetadataProperty(string name, string? value);
	#endregion

	#region Get app metadata property functions
	/// <summary>Gets the value of a metadata property for the app.</summary>
	/// <param name="name">The name of the metadata property to get.</param>
	/// <returns>The current value of the metadata property, or the default value if it is not set.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetAppMetadataProperty</c>, and it is thread safe, 
	/// but other calls to <see cref="SetAppMetadataProperty(byte*, byte*)"/> might free it.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetAppMetadataProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetAppMetadataProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetAppMetadataProperty(byte* name);

	/// <inheritdoc cref="GetAppMetadataProperty(byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_GetAppMetadataProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetAppMetadataProperty(ReadOnlySpan<byte> name);

	/// <inheritdoc cref="GetAppMetadataProperty(byte*)"/>
	[LibraryImport(LibName, EntryPoint = "SDL_GetAppMetadataProperty", StringMarshalling = StringMarshalling.Utf8)]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetAppMetadataProperty(string? name);
	#endregion
}
