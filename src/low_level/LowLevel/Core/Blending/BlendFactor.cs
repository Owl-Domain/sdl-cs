namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// The normalized factor used to multiply pixel components.
	/// </summary>
	/// <remarks>
	/// Some renderers do not provide an alpha component for the default render target.
	/// The <see cref="DestinationAlpha"/> and <see cref="OneMinusDestinationAlpha"/> factors do not have an effect in this case.<br/>
	/// <br/>
	/// The blend factors are multiplied with the pixels from a drawing operation (source) and the pixels from the render target (destination) before the blend operation.<br/>
	/// <br/>
	/// The comma-separated factors listed above are always applied in the component order: red, green, blue, and alpha.<br/>
	/// <br/>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_BlendFactor</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_BlendFactor"/>.
	/// </remarks>
	public enum BlendFactor : uint
	{
		/// <summary>Every component is multiplied by <c>0</c>.</summary>
		Zero = 0x1,

		/// <summary>Every component is multiplied by <c>1</c>.</summary>
		One = 0x2,

		/// <summary>Every component is multiplied by the matching component in the source color.</summary>
		SourceColor = 0x3,

		/// <summary>Every component is multiplied by inverse of the matching component in the source color.</summary>
		OneMinusSourceColor = 0x4,

		/// <summary>Every component is multiplied by the source color's alpha channel.</summary>
		SourceAlpha = 0x5,

		/// <summary>Every component is multiplied by the inverse of the source color's alpha channel.</summary>
		OneMinusSourceAlpha = 0x6,

		/// <summary>Every component is multiplied by the matching component in the destination color.</summary>
		DestinationColor = 0x7,

		/// <summary>Every component is multiplied by inverse of the matching component in the destination color.</summary>
		OneMinusDestinationColor = 0x8,

		/// <summary>Every component is multiplied by the destination color's alpha channel.</summary>
		DestinationAlpha = 0x9,

		/// <summary>Every component is multiplied by the inverse of the destination color's alpha channel.</summary>
		OneMinusDestinationAlpha = 0xa,
	}
	#endregion
}
