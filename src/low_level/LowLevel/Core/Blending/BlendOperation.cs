namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// The blend operation used when combining source and destination pixel components.
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_BlendOperation</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_BlendOperation"/>.
	/// </remarks>
	public enum BlendOperation : uint
	{
		/// <summary>The source and destination pixel components are combined.</summary>
		/// <remarks>Supported by all renderers.</remarks>
		Add = 0x1,

		/// <summary>The source and destination pixel components are subtracted (<c>source - destination</c>).</summary>
		/// <remarks>Supported by: <c>D3D</c>, <c>OpenGL</c>, <c>OpenGLES</c> and <c>Vulkan</c>.</remarks>
		Subtract = 0x2,

		/// <summary>The source and destination pixel components are subtracted (<c>destination - source</c>).</summary>
		/// <remarks>Supported by: <c>D3D</c>, <c>OpenGL</c>, <c>OpenGLES</c> and <c>Vulkan</c>.</remarks>
		ReverseSubtract = 0x3,

		/// <summary>The smaller value between the source and the destination is used.</summary>
		/// <remarks>Supported by: <c>D3D</c>, <c>OpenGL</c>, <c>OpenGLES</c> and <c>Vulkan</c>.</remarks>
		Minimum = 0x4,

		/// <summary>The bigger value between the source and the destination is used.</summary>
		/// <remarks>Supported by: <c>D3D</c>, <c>OpenGL</c>, <c>OpenGLES</c> and <c>Vulkan</c>.</remarks>
		Maximum = 0x5,
	}
	#endregion
}
