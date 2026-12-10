namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>The initialization flags for <see cref="Init(InitFlags)"/> and <see cref="InitSubSystem(InitFlags)"/>.</summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_InitFlags</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_InitFlags"/>.
	/// </remarks>
	[Flags]
	public enum InitFlags : uint
	{
		/// <summary>No initialization flags are specified.</summary>
		None = 0,

		/// <summary>The audio subsystem should be initialized.</summary>
		/// <remarks>This implies that the <see cref="Events"/> subsystem should be initialized too.</remarks>
		Audio = 0x10u,

		/// <summary>The video subsystem should be initialized.</summary>
		/// <remarks>
		/// This implies that the <see cref="Events"/> subsystem should be initialized too.
		/// <br/>
		/// The video subsystem should only be initialized on the main thread.
		/// </remarks>
		Video = 0x20u,

		/// <summary>The joystick subsystem should be initialized.</summary>
		/// <remarks>This implies that the <see cref="Events"/> subsystem should be initialized too.</remarks>
		Joystick = 0x200u,

		/// <summary>The haptic subsystem should be initialized.</summary>
		Haptic = 0x1000u,

		/// <summary>The gamepad subsystem should be initialized.</summary>
		/// <remarks>This implies that the <see cref="Joystick"/> subsystem should be initialized too.</remarks>
		Gamepad = 0x2000u,

		/// <summary>The event subsystem should be initialized.</summary>
		Events = 0x4000u,

		/// <summary>The sensor subsystem should be initialized.</summary>
		/// <remarks>This implies that the <see cref="Events"/> subsystem should be initialized too.</remarks>
		Sensor = 0x8000u,

		/// <summary>The camera subsystem should be initialized.</summary>
		/// <remarks>This implies that the <see cref="Events"/> subsystem should be initialized too.</remarks>
		Camera = 0x10000u
	}
	#endregion
}
