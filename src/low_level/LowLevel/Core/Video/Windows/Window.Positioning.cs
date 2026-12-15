namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	partial struct Window
	{
		#region Constants
		/// <summary>A magic value used with <see cref="CenteredOnDisplay(DisplayId)"/>.</summary>
		/// <remarks>
		/// Generally this value isn't used directly, bur rather through <see cref="CenteredOnDisplay(DisplayId)"/>.
		/// <br/>
		/// This value is available since SDL 3.2.0 as <c>SDL_WINDOWPOS_CENTERED_MASK</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WINDOWPOS_CENTERED_MASK"/>.
		/// </remarks>
		public const long CenteredMask = 0x2fff0000u;

		/// <summary>A magic value used with <see cref="UndefinedPositionOnDisplay(DisplayId)"/>.</summary>
		/// <remarks>
		/// Generally this value isn't used directly, bur rather through <see cref="UndefinedPositionOnDisplay(DisplayId)"/>.
		/// <br/>
		/// This value is available since SDL 3.2.0 as <c>SDL_WINDOWPOS_UNDEFINED_MASK</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WINDOWPOS_UNDEFINED_MASK"/>.
		/// </remarks>
		public const long UndefinedPositionMask = 0x1fff0000u;

		/// <summary>The special number to use for specifying that a window should be positioned in the center of the primary display.</summary>
		/// <remarks>
		/// This is the same as <see cref="CenteredOnDisplay(DisplayId)"/> for the primary display.<br/>
		/// <br/>
		/// This value is available since SDL 3.2.0 as <c>SDL_WINDOWPOS_CENTERED</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WINDOWPOS_CENTERED"/>.
		/// </remarks>
		public const long Centered = CenteredMask;

		/// <summary>The special number to use for specifying that a window should be positioned somewhere on the primary display.</summary>
		/// <remarks>
		/// This is the same as <see cref="UndefinedPositionOnDisplay(DisplayId)"/> for the primary display.<br/>
		/// <br/>
		/// This value is available since SDL 3.2.0 as <c>SDL_WINDOWPOS_UNDEFINED</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WINDOWPOS_UNDEFINED"/>.
		/// </remarks>
		public const long UndefinedPosition = UndefinedPositionMask;
		#endregion

		#region Functions
		/// <summary>Gets the special number to use for specifying that a window should be positioned in the center of the given <paramref name="display"/>.</summary>
		/// <param name="display">The display to use.</param>
		/// <returns>The special number that can be used to mark the window as being positioned in the center of the given <paramref name="display"/>.</returns>
		/// <remarks>
		/// This function is a replacement for a macro that is available since SDL 3.2.0 as <c>SDL_WINDOWPOS_CENTERED_DISPLAY</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WINDOWPOS_CENTERED_DISPLAY"/>.
		/// </remarks>
		public static long CenteredOnDisplay(DisplayId display) => CenteredMask | display.Id;

		/// <summary>Gets the special number to use for specifying that a window should be positioned somewhere on the given <paramref name="display"/>.</summary>
		/// <param name="display">The display to use.</param>
		/// <returns>The special number that can be used to mark the window as being positioned somewhere on the given <paramref name="display"/>.</returns>
		/// <remarks>
		/// This function is a replacement for a macro that is available since SDL 3.2.0 as <c>SDL_WINDOWPOS_UNDEFINED_DISPLAY</c>.<br/>
		/// <br/>
		/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_WINDOWPOS_UNDEFINED_DISPLAY"/>.
		/// </remarks>
		public static long UndefinedPositionOnDisplay(DisplayId display) => UndefinedPositionMask | display.Id;
		#endregion
	}
	#endregion
}
