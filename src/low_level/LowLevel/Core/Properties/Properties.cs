namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Nested types
	/// <summary>Represents a delegate invoked by SDL to clean up a custom property value.</summary>
	/// <param name="userData">The app defined pointer passed to the callback.</param>
	/// <param name="value">The pointer assigned to the property value to clean up.</param>
	/// <remarks>
	/// This should release any resources associated with the given <paramref name="value"/> that are no longer needed.<br/>
	/// This callback is set per-property, different properties in the same group can have different cleanup callbacks.<br/>
	/// <br/>
	/// This callback will be called during <see cref="SetPointerPropertyWithCleanup(PropertiesId, String, void*, CleanupPropertyCallback?, void*)"/>
	/// if the function fails for any reason.<br/>
	/// <br/>
	/// This callback is available since SDL 3.2.0 as <c>SDL_CleanupPropertyCallback</c>, and it may fire without
	/// any locks held; if this is a concern, then the app should provide its own locking mechanism.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CleanupPropertyCallback"/>.
	/// </remarks>
	public delegate void CleanupPropertyCallback(void* userData, void* value);

	/// <summary>Represents a delegate invoked by SDL to clean up a custom property value.</summary>
	/// <param name="value">The pointer assigned to the property value to clean up.</param>
	/// <remarks>
	/// This is a special callback that will allow managed and local functions to be used for the
	/// callback, however it will no longer be able to accept any custom <c>userData</c> values.<br/>
	/// <br/>
	/// This should release any resources associated with the given <paramref name="value"/> that are no longer needed.<br/>
	/// This callback is set per-property, different properties in the same group can have different cleanup callbacks.<br/>
	/// This callback will be called during <see cref="SetPointerPropertyWithCleanup(PropertiesId, String, void*, CleanupPropertyCallback?, void*)"/>
	/// if the function fails for any reason.<br/>
	/// <br/>
	/// This callback is available since SDL 3.2.0 as <c>SDL_CleanupPropertyCallback</c>, and it may fire without
	/// any locks held; if this is a concern, then the app should provide its own locking mechanism.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CleanupPropertyCallback"/>.
	/// </remarks>
	public delegate void ManagedCleanupPropertyCallback(void* value);

	/// <summary>Represents a delegate invoked by SDL when enumerating through a group of properties.</summary>
	/// <param name="userData">The app defined pointer passed to the callback.</param>
	/// <param name="properties">The group of properties that is being enumerated.</param>
	/// <param name="name">A pointer to the UTF-8 encoded name of the currently enumerated property.</param>
	/// <remarks>
	/// This callback is available since SDL 3.2.0 as <c>SDL_EnumeratePropertiesCallback</c>,
	/// a lock will be held on the given <paramref name="properties"/> during the enumeration.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_EnumeratePropertiesCallback"/>.
	/// </remarks>
	public delegate void EnumeratePropertyCallback(void* userData, PropertiesId properties, byte* name);

	/// <summary>Represents a delegate invoked by SDL when enumerating through a group of properties.</summary>
	/// <param name="properties">The group of properties that is being enumerated.</param>
	/// <param name="name">A pointer to the UTF-8 encoded name of the currently enumerated property.</param>
	/// <remarks>
	/// This is a special callback that will allow managed and local functions to be used for the
	/// callback, however it will no longer be able to accept any custom <c>userData</c> values.<br/>
	/// <br/>
	/// This callback is available since SDL 3.2.0 as <c>SDL_EnumeratePropertiesCallback</c>,
	/// a lock will be held on the given <paramref name="properties"/> during the enumeration.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_EnumeratePropertiesCallback"/>.
	/// </remarks>
	public delegate void ManagedEnumeratePropertyCallback(PropertiesId properties, string name);
	#endregion

	#region Functions
	/// <summary>Clears a property with the given <paramref name="name"/> from the <paramref name="properties"/> object.</summary>
	/// <param name="properties">The properties object to modify.</param>
	/// <param name="name">The hint to set.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_ClearProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ClearProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_ClearProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool ClearProperty(PropertiesId properties, String name);

	/// <summary>Copies the group of properties from the <paramref name="source"/> to the <paramref name="destination"/>.</summary>
	/// <param name="source">The source group of properties.</param>
	/// <param name="destination">The destination group of properties.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// Copies all the properties excluding the ones that require cleanup. Any properties
	/// that already exist on the <paramref name="destination"/> will be overwritten.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CopyProperties</c>, and it is thread-safe, but it requires the
	/// locks to be acquired for both the <paramref name="source"/> and <paramref name="destination"/> property groups.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CopyProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CopyProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool CopyProperties(PropertiesId source, PropertiesId destination);

	/// <summary>Creates a new group of properties.</summary>
	/// <returns>A newly created group or properties, or <c>0</c> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// All properties are automatically destroyed when <see cref="Quit"/> is called.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_CreateProperties</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_CreateProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_CreateProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial PropertiesId CreateProperties();

	/// <summary>Destroys the given group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to destroy.</param>
	/// <remarks>
	/// When called, all properties are deleted and their cleanup functions (if any) will be called.<br/>
	/// All properties are also automatically destroyed when <see cref="Quit"/> is called.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_DestroyProperties</c>, and it is thread-safe,
	/// but it should not be called when something else holds a lock on the given <paramref name="properties"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DestroyProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_DestroyProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void DestroyProperties(PropertiesId properties);

	/// <summary>Gets the global SDL properties.</summary>
	/// <returns>The global SDL properties, or <c>0</c> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetGlobalProperties</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetGlobalProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetGlobalProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial PropertiesId GetGlobalProperties();

	/// <summary>Locks the given group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to lock.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// Obtains a multi-threaded lock for these properties. Other threads will wait while trying to lock
	/// these properties until they are unlocked. Properties must be unlocked before they are destroyed.<br/>
	/// <br/>
	/// The lock is automatically taken when setting individual properties, this function is only needed when you want to
	/// set several properties atomically or want to guarantee that properties being queried aren't freed in another thread.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_LockProperties</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_LockProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_LockProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool LockProperties(PropertiesId properties);

	/// <summary>Unlocks the given group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to unlock.</param>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_UnlockProperties</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_UnlockProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_UnlockProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void UnlockProperties(PropertiesId properties);

	/// <summary>Gets the number of property items available in the given group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to check.</param>
	/// <returns>The number of property items available in the given group of <paramref name="properties"/>.</returns>
	/// <remarks>
	/// For an invalid <paramref name="properties"/> id this returns <c>0</c> and does not set an error.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetNumProperties</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetNumProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetNumProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial int GetNumProperties(PropertiesId properties);

	/// <summary>Checks whether the given <paramref name="properties"/> object has a property with the given <paramref name="name"/>.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to check for.</param>
	/// <returns><see langword="true"/> if the property exists, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_HasProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_HasProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_HasProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool HasProperty(PropertiesId properties, String name);

	/// <summary>Gets the type of the property with the given <paramref name="name"/> from the given <paramref name="properties"/> object.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to get the type of.</param>
	/// <returns>The type of the property, or <see cref="PropertyType.Invalid"/> if the property doesn't exist.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetPropertyType</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetPropertyType"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetPropertyType")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial PropertyType GetPropertyType(PropertiesId properties, String name);
	#endregion

	#region Get property functions
	/// <summary>Gets a floating point property from a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to get.</param>
	/// <param name="defaultValue">The default value to return if the property doesn't exist, or it isn't a floating point property.</param>
	/// <returns>The value of the property, or <paramref name="defaultValue"/> if the property doesn't exist, or it isn't a floating point property.</returns>
	/// <remarks>
	/// You can use <see cref="GetPropertyType(PropertiesId, String)"/> to check whether the property exists, and whether it is a floating point property.<br/>
	/// <br/>
	/// By convention, the names of properties that SDL exposes on objects will start with <c>SDL.</c>, and properties that SDL uses internally
	/// will start with <c>SDL.internal.</c>. These should be considered read-only and should not be modified by applications.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetFloatProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetFloatProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetFloatProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial float GetFloatProperty(PropertiesId properties, String name, float defaultValue = default);

	/// <summary>Gets a boolean property from a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to get.</param>
	/// <param name="defaultValue">The default value to return if the property doesn't exist, or it isn't a boolean property.</param>
	/// <returns>The value of the property, or <paramref name="defaultValue"/> if the property doesn't exist, or it isn't a boolean property.</returns>
	/// <remarks>
	/// You can use <see cref="GetPropertyType(PropertiesId, String)"/> to check whether the property exists, and whether it is a boolean property.<br/>
	/// <br/>
	/// By convention, the names of properties that SDL exposes on objects will start with <c>SDL.</c>, and properties that SDL uses internally
	/// will start with <c>SDL.internal.</c>. These should be considered read-only and should not be modified by applications.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetBooleanProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetBooleanProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetBooleanProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetBooleanProperty(PropertiesId properties, String name, [MarshalAs(BoolType)] bool defaultValue = default);

	/// <summary>Gets a number property from a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to get.</param>
	/// <param name="defaultValue">The default value to return if the property doesn't exist, or it isn't a number property.</param>
	/// <returns>The value of the property, or <paramref name="defaultValue"/> if the property doesn't exist, or it isn't a number property.</returns>
	/// <remarks>
	/// You can use <see cref="GetPropertyType(PropertiesId, String)"/> to check whether the property exists, and whether it is a number property.<br/>
	/// <br/>
	/// By convention, the names of properties that SDL exposes on objects will start with <c>SDL.</c>, and properties that SDL uses internally
	/// will start with <c>SDL.internal.</c>. These should be considered read-only and should not be modified by applications.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetNumberProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetNumberProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetNumberProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial long GetNumberProperty(PropertiesId properties, String name, long defaultValue = default);

	/// <summary>Gets a pointer property from a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to get.</param>
	/// <param name="defaultValue">The default value to return if the property doesn't exist, or it isn't a pointer property.</param>
	/// <returns>The value of the property, or <paramref name="defaultValue"/> if the property doesn't exist, or it isn't a pointer property.</returns>
	/// <remarks>
	/// You can use <see cref="GetPropertyType(PropertiesId, String)"/> to check whether the property exists, and whether it is a pointer property.<br/>
	/// <br/>
	/// By convention, the names of properties that SDL exposes on objects will start with <c>SDL.</c>, and properties that SDL uses internally
	/// will start with <c>SDL.internal.</c>. These should be considered read-only and should not be modified by applications.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetPointerProperty</c>, and it is thread-safe, but
	/// the data returned is not protected and could potentially be freed from another thread, if you need to avoid this,
	/// use <see cref="LockProperties(PropertiesId)"/> and <see cref="UnlockProperties(PropertiesId)"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetPointerProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetPointerProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void* GetPointerProperty(PropertiesId properties, String name, void* defaultValue = default);

	/// <summary>Gets a string property from a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The properties object to query.</param>
	/// <param name="name">The name of the property to get.</param>
	/// <param name="defaultValue">The default value to return if the property doesn't exist, or it isn't a string property.</param>
	/// <returns>The value of the property, or <paramref name="defaultValue"/> if the property doesn't exist, or it isn't a string property.</returns>
	/// <remarks>
	/// You can use <see cref="GetPropertyType(PropertiesId, String)"/> to check whether the property exists, and whether it is a string property.<br/>
	/// <br/>
	/// By convention, the names of properties that SDL exposes on objects will start with <c>SDL.</c>, and properties that SDL uses internally
	/// will start with <c>SDL.internal.</c>. These should be considered read-only and should not be modified by applications.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetStringProperty</c>, and it is thread-safe, but
	/// the data returned is not protected and could potentially be freed from another thread, if you need to avoid this,
	/// use <see cref="LockProperties(PropertiesId)"/> and <see cref="UnlockProperties(PropertiesId)"/>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetStringProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetStringProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetStringProperty(PropertiesId properties, String name, String defaultValue = default);

	/// <inheritdoc cref="GetFloatProperty(PropertiesId, String, float)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetProperty(PropertiesId properties, String name, float defaultValue) => GetFloatProperty(properties, name, defaultValue);

	/// <inheritdoc cref="GetBooleanProperty(PropertiesId, String, bool)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetProperty(PropertiesId properties, String name, bool defaultValue) => GetBooleanProperty(properties, name, defaultValue);

	/// <inheritdoc cref="GetNumberProperty(PropertiesId, String, long)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static long GetProperty(PropertiesId properties, String name, long defaultValue) => GetNumberProperty(properties, name, defaultValue);

	/// <inheritdoc cref="GetPointerProperty(PropertiesId, String, void*)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void* GetProperty(PropertiesId properties, String name, void* defaultValue) => GetPointerProperty(properties, name, defaultValue);

	/// <inheritdoc cref="GetStringProperty(PropertiesId, String, String)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static String GetProperty(PropertiesId properties, String name, String defaultValue) => GetStringProperty(properties, name, defaultValue);
	#endregion

	#region Set property functions
	/// <summary>Sets a floating point property in a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetFloatProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetFloatProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetFloatProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetFloatProperty(PropertiesId properties, String name, float value);

	/// <summary>Sets a boolean property in a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetBooleanProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetBooleanProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetBooleanProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetBooleanProperty(PropertiesId properties, String name, [MarshalAs(BoolType)] bool value);

	/// <summary>Sets a number property in a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetNumberProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetNumberProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetNumberProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetNumberProperty(PropertiesId properties, String name, long value);

	/// <summary>Sets a pointer property in a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property, or <see langword="null"/> to delete the property.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetPointerProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetPointerProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetPointerProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetPointerProperty(PropertiesId properties, String name, void* value);

	/// <summary>Sets a pointer property in a group of <paramref name="properties"/>, along with a cleanup function that is called when the property is deleted.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property, or <see langword="null"/> to delete the property.</param>
	/// <param name="callback">
	/// The function to call when this property is deleted, or <see langword="null"/> if no cleanup is necessary.<br/>
	/// Make sure to keep a reference to this callback somewhere to avoid the C# garbage collector from cleaning it up.
	/// </param>
	/// <param name="userData">A pointer that is passed to the cleanup function <paramref name="callback"/>.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The cleanup function <paramref name="callback"/> will also be called if setting the property fails for any reason.<br/>
	/// For simply setting basic data types like numbers, bools, or strings use <see cref="SetNumberProperty(PropertiesId, String, long)"/>,
	/// <see cref="SetBooleanProperty(PropertiesId, String, bool)"/> or <see cref="SetStringProperty(PropertiesId, String, String)"/> instead, as
	/// those functions will handle cleanup on your behalf. This function is only for more complex, custom data.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetPointerPropertyWithCleanup</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetPointerPropertyWithCleanup"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetPointerPropertyWithCleanup")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetPointerPropertyWithCleanup(PropertiesId properties, String name, void* value, CleanupPropertyCallback? callback, void* userData);

	/// <summary>Sets a pointer property in a group of <paramref name="properties"/>, along with a cleanup function that is called when the property is deleted.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property, or <see langword="null"/> to delete the property.</param>
	/// <param name="callback">The function to call when this property is deleted.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The cleanup function <paramref name="callback"/> will also be called if setting the property fails for any reason.<br/>
	/// For simply setting basic data types like numbers, bools, or strings use <see cref="SetNumberProperty(PropertiesId, String, long)"/>,
	/// <see cref="SetBooleanProperty(PropertiesId, String, bool)"/> or <see cref="SetStringProperty(PropertiesId, String, String)"/> instead, as
	/// those functions will handle cleanup on your behalf. This function is only for more complex, custom data.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetPointerPropertyWithCleanup</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetPointerPropertyWithCleanup"/>.
	/// </remarks>
	public static bool SetPointerPropertyWithCleanup(PropertiesId properties, String name, void* value, ManagedCleanupPropertyCallback callback)
	{
		void* marker = CallbackManager.RegisterCleanupProperty(callback);
		return SetPointerPropertyWithCleanup(properties, name, value, CallbackManager.CleanupProperty, marker);
	}

	/// <summary>Sets a string property in a group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to modify.</param>
	/// <param name="name">The name of the property to modify.</param>
	/// <param name="value">The new value of the property, or <see langword="null"/> to delete the property.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function makes a copy of the given string <paramref name="value"/>, the caller does not have to preserve the data after this call completes.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetStringProperty</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetStringProperty"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetStringProperty")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetStringProperty(PropertiesId properties, String name, String value);

	/// <inheritdoc cref="SetFloatProperty(PropertiesId, String, float)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, float value) => SetFloatProperty(properties, name, value);

	/// <inheritdoc cref="SetBooleanProperty(PropertiesId, String, bool)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, bool value) => SetBooleanProperty(properties, name, value);

	/// <inheritdoc cref="SetNumberProperty(PropertiesId, String, long)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, long value) => SetNumberProperty(properties, name, value);

	/// <inheritdoc cref="SetPointerProperty(PropertiesId, String, void*)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, void* value) => SetPointerProperty(properties, name, value);

	/// <inheritdoc cref="SetPointerPropertyWithCleanup(PropertiesId, String, void*, CleanupPropertyCallback?, void*)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetPointerProperty(PropertiesId properties, String name, void* value, CleanupPropertyCallback? callback, void* userData)
	{
		return SetPointerPropertyWithCleanup(properties, name, value, callback, userData);
	}

	/// <inheritdoc cref="SetPointerPropertyWithCleanup(PropertiesId, String, void*, ManagedCleanupPropertyCallback)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetPointerProperty(PropertiesId properties, String name, void* value, ManagedCleanupPropertyCallback callback)
	{
		return SetPointerPropertyWithCleanup(properties, name, value, callback);
	}

	/// <inheritdoc cref="SetPointerPropertyWithCleanup(PropertiesId, String, void*, CleanupPropertyCallback?, void*)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, void* value, CleanupPropertyCallback? callback, void* userData)
	{
		return SetPointerPropertyWithCleanup(properties, name, value, callback, userData);
	}

	/// <inheritdoc cref="SetPointerPropertyWithCleanup(PropertiesId, String, void*, ManagedCleanupPropertyCallback)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, void* value, ManagedCleanupPropertyCallback callback)
	{
		return SetPointerPropertyWithCleanup(properties, name, value, callback);
	}

	/// <inheritdoc cref="SetStringProperty(PropertiesId, String, String)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SetProperty(PropertiesId properties, String name, String value) => SetStringProperty(properties, name, value);
	#endregion

	#region Enumerate property functions
	/// <summary>Enumerates the properties in a group of properties.</summary>
	/// <param name="properties">The properties to enumerate.</param>
	/// <param name="callback">The callback to invoke for each enumerated property.</param>
	/// <param name="userData">The custom data to pass into the <paramref name="callback"/>.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_EnumerateProperties</c>, and it is thread-safe, 
	/// a lock will be held on the given <paramref name="properties"/> while enumerating.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_EnumerateProperties"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_EnumerateProperties")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool EnumerateProperties(PropertiesId properties, EnumeratePropertyCallback callback, void* userData);

	/// <summary>Enumerates all of the properties in the given group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to enumerate.</param>
	/// <param name="callback">The callback to invoke for each enumerated property.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> on failure, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_EnumerateProperties</c>, and it is thread-safe, 
	/// a lock will be held on the given <paramref name="properties"/> while enumerating.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_EnumerateProperties"/>.
	/// </remarks>
	public static bool EnumerateProperties(PropertiesId properties, ManagedEnumeratePropertyCallback callback)
	{
		void* marker = CallbackManager.RegisterEnumerateProperty(callback);
		try
		{
			return EnumerateProperties(properties, CallbackManager.EnumerateProperty, marker);
		}
		finally
		{
			CallbackManager.UnregisterEnumerateProperty(marker);
		}
	}

	/// <summary>Enumerates all of the properties in the given group of <paramref name="properties"/>.</summary>
	/// <param name="properties">The group of properties to enumerate.</param>
	/// <returns>The list of the properties in the given group of <paramref name="properties"/>.</returns>
	public static IReadOnlyList<string> GetProperties(PropertiesId properties)
	{
		List<string> names = [];

		EnumerateProperties(properties, (p, name) => names.Add(name));
		return names;
	}
	#endregion
}
