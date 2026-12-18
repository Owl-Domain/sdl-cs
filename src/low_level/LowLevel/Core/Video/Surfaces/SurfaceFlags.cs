namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// The different flags of a <see cref="Surface"/>.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_SurfaceFlags</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_SurfaceFlags"/>.
	/// </remarks>
	[Flags]
	public enum SurfaceFlags : uint
	{
		/// <summary>No surface flags are specified.</summary>
		None = 0,

		/// <summary>The surface uses preallocated pixel memory.</summary>
		Preallocated = 0x1,

		/// <summary>The surface needs to be locked to access the pixels.</summary>
		LockNeeded = 0x2,

		/// <summary>The surface is currently locked.</summary>
		Locked = 0x4,

		/// <summary>
		/// The surface uses pixel memory that has been allocated with
		/// <see href="https://wiki.libsdl.org/SDL3/SDL_aligned_alloc">SDL_aligned_alloc</see>.
		/// </summary>
		SimdAligned = 0x8,
	}
	#endregion
}
