using System.Globalization;

namespace OwlDomain.SDL3;

partial class SDL
{
	#region GetHint functions
	/// <summary>Gets the value of a hint.</summary>
	/// <param name="name">The hint to query.</param>
	/// <returns>Returns the string value of a hint or <see langword="null"/> if the hint isn't set.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetHint</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetHint"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetHint")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial String GetHint(String name);
	#endregion

	#region GetHintBoolean functions
	/// <summary>Gets the <see langword="bool"/> value of a hint variable.</summary>
	/// <param name="name">The hint to query.</param>
	/// <param name="defaultValue">The value to return if the hint does not exist.</param>
	/// <returns>Returns the <see langword="bool"/> value of a hint or the provided <paramref name="defaultValue"/> if the hint does not exist.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetHintBoolean</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetHintBoolean"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetHintBoolean")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetHintBoolean(String name, [MarshalAs(BoolType)] bool defaultValue);

	/// <summary>
	/// Get the <see langword="bool"/> value of a hint variable.
	/// </summary>
	/// <param name="name">The hint to query.</param>
	/// <param name="defaultValue">The value to return if the hint does not exist.</param>
	/// <returns>Returns the <see langword="bool"/> value of a hint or the provided <paramref name="defaultValue"/> if the hint does not exist.</returns>
	/// <remarks>
	/// This is an alias for the <see cref="GetHintBoolean(String, bool)"/> function.<br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetHintBoolean</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetHintBoolean"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetHint(String name, [MarshalAs(BoolType)] bool defaultValue) => GetHintBoolean(name, defaultValue);
	#endregion

	#region ResetHint functions
	/// <summary>
	/// Reset a hint to the default value.
	/// </summary>
	/// <param name="name">The hint to set.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This will reset a hint to the value of the environment variable, or
	/// <see langword="null"/> if the environment isn't set.
	/// Callbacks will be called normally with this change.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_ResetHint</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ResetHint"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_ResetHint")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool ResetHint(String name);
	#endregion

	#region ResetHints functions
	/// <summary>
	/// Reset all hints to the default values.
	/// </summary>
	/// <remarks>
	/// This will reset all hints to the value of the associated environment variable, or
	/// <see langword="null"/> if the environment isn't set.
	/// Callbacks will be called normally with this change.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_ResetHints</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ResetHints"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_ResetHints")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial void ResetHints();
	#endregion

	#region SetHint functions
	/// <summary>
	/// Set a hint with <see cref="HintPriority.Normal"/>.
	/// </summary>
	/// <param name="name">The hint to set.</param>
	/// <param name="value">The value of the hint variable.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// Hints will not be set if there is an existing <see cref="HintPriority.Override"/> hint or environment variable that takes precedence.
	/// You can use <see cref="SetHintWithPriority(String, String, HintPriority)"/> to set the hint with <see cref="HintPriority.Override"/> instead.
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetHint</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetHint"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetHint")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetHint(String name, String value);

	/// <summary>
	/// Set a hint with a specific priority.
	/// </summary>
	/// <param name="name">The hint to set.</param>
	/// <param name="value">The value of the hint variable.</param>
	/// <param name="priority">The priority level for the hint.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The priority controls the behavior when setting a hint that already has a value.
	/// Hints will replace existing hints of their priority and lower.
	/// Environment variables are considered to have <see cref="HintPriority.Override"/> priority.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetHintWithPriority</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetHintWithPriority"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_SetHintWithPriority")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool SetHintWithPriority(String name, String value, HintPriority priority);

	/// <inheritdoc cref="SetHintWithPriority(String, String, HintPriority)"/>
	public static bool SetHint(String name, String value, HintPriority priority) => SetHintWithPriority(name, value, priority);

	/// <summary>
	/// Set a hint with a specific priority.
	/// </summary>
	/// <param name="name">The hint to set.</param>
	/// <param name="value">The value of the hint variable.</param>
	/// <param name="priority">The priority level for the hint.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The priority controls the behavior when setting a hint that already has a value.
	/// Hints will replace existing hints of their priority and lower.
	/// Environment variables are considered to have <see cref="HintPriority.Override"/> priority.<br/>
	/// <br/>
	/// This is a helper for the <see cref="SetHintWithPriority(String, String, HintPriority)"/> function.<br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetHintWithPriority</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetHintWithPriority"/>.
	/// </remarks>
	public static bool SetHint(String name, bool value, HintPriority priority = HintPriority.Normal) => SetHintWithPriority(name, value ? "1" : "0", priority);

	/// <summary>
	/// Set a hint with a specific priority.
	/// </summary>
	/// <param name="name">The hint to set.</param>
	/// <param name="value">The value of the hint variable.</param>
	/// <param name="priority">The priority level for the hint.</param>
	/// <returns>Returns <see langword="true"/> on success or <see langword="false"/> on failure; call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// The priority controls the behavior when setting a hint that already has a value.
	/// Hints will replace existing hints of their priority and lower.
	/// Environment variables are considered to have <see cref="HintPriority.Override"/> priority.<br/>
	/// <br/>
	/// This is a helper for the <see cref="SetHintWithPriority(String, String, HintPriority)"/> function.<br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_SetHintWithPriority</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SetHintWithPriority"/>.
	/// </remarks>
	public static bool SetHint(String name, int value, HintPriority priority = HintPriority.Normal) => SetHint(name, value.ToString("D", CultureInfo.InvariantCulture), priority);
	#endregion
}
