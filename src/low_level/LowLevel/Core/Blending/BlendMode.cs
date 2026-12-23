namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// A set of blend modes used in drawing operations.
	/// </summary>
	/// <remarks>
	/// The predefined blend modes are supported everywhere.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_BlendMode</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_BlendMode"/>.
	/// </remarks>
	public enum BlendMode : uint
	{
		/// <summary>No blending.</summary>
		/// <remarks>The destination is set directly to the source.</remarks>
		None = 0,

		/// <summary>Alpha blending.</summary>
		/// <remarks>
		/// Defined as:
		/// <list type="bullet">
		/// <item><c>destination.RGB</c> = <c>(source.RGB * source.Alpha) + (destination.RGB * (1 - source.Alpha))</c>.</item>
		/// <item><c>destination.Alpha</c> = <c>source.Alpha + (destination.Alpha * (1 - source.Alpha))</c>.</item>
		/// </list>
		/// This value is available since SDL 3.2.0 as <c>SDL_BLENDMODE_BLEND</c>, the name was changed for clarity.
		/// </remarks>
		Alpha = 0x1u,

		/// <summary>Pre-multiplied alpha blending.</summary>
		/// <remarks>
		/// Defined as:
		/// <list type="bullet">
		/// <item><c>destination.RGBA</c> = <c>source.RGBA + (destination.RGBA * (1 - source.Alpha))</c>.</item>
		/// </list>
		/// This value is available since SDL 3.2.0 as <c>SDL_BLENDMODE_BLEND_PREMULTIPLIED</c>, the name was changed for clarity.
		/// </remarks>
		AlphaPremultiplied = 0x10u,

		/// <summary>Additive blending.</summary>
		/// <remarks>
		/// Defined as:
		/// <list type="bullet">
		/// <item><c>destination.RGB</c> = <c>(source.RGB * source.Alpha) + destination.RGB</c>.</item>
		/// <item><c>destination.Alpha</c> = <c>destination.Alpha</c>.</item>
		/// </list>
		/// </remarks>
		Add = 0x2u,

		/// <summary>Pre-multiplied additive blending.</summary>
		/// <remarks>
		/// Defined as:
		/// <list type="bullet">
		/// <item><c>destination.RGB</c> = <c>source.RGB + destination.RGB</c>.</item>
		/// <item><c>destination.Alpha</c> = <c>destination.Alpha</c>.</item>
		/// </list>
		/// </remarks>
		AddPremultiplied = 0x20u,

		/// <summary>Color modulation blending.</summary>
		/// <remarks>
		/// Defined as:
		/// <list type="bullet">
		/// <item><c>destination.RGB</c> = <c>source.RGB * destination.RGB</c>.</item>
		/// <item><c>destination.Alpha</c> = <c>destination.Alpha</c>.</item>
		/// </list>
		/// </remarks>
		Modulate = 0x4u,

		/// <summary>Color multiplication blending.</summary>
		/// <remarks>
		/// Defined as:
		/// <list type="bullet">
		/// <item><c>destination.RGB</c> = <c>(source.RGB * destination.RGB) + (destination.RGB * (1 - source.Alpha))</c>.</item>
		/// <item><c>destination.Alpha</c> = <c>destination.Alpha</c>.</item>
		/// </list>
		/// </remarks>
		Multiply = 0x8u,

		/// <summary>An invalid blend mode.</summary>
		Invalid = 0x7fffffffu
	}
	#endregion
}
