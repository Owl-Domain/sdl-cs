namespace OwlDomain.SDL3;

partial class SDL
{
	#region Compose custom blend mode functions
	/// <summary>Composes a custom blend mode for renderers.</summary>
	/// <param name="sourceColorFactor">The blend factor applied to the red, green and blue components of the source pixels.</param>
	/// <param name="destinationColorFactor">The blend factor applied to the red, green and blue components of the destination pixels.</param>
	/// <param name="colorOperation">The blend operation use dto combine the red, green and blue components of the source and destination pixels.</param>
	/// <param name="sourceAlphaFactor">The blend factor applied to the alpha component of the source pixels.</param>
	/// <param name="destinationAlphaFactor">The blend factor applied to the alpha component of the destination pixels.</param>
	/// <param name="alphaOperation">The blend operation used to combine the alpha component of the source and destination pixels.</param>
	/// <returns>The blend mode that represents the chosen factors and operations.</returns>
	/// <remarks>
	/// A blend mode controls how the pixels from a drawing operation (source) get combined with the pixels from the render target (destination).
	/// First, the components of the source and destination pixels get multiplied with their blend factors.
	/// Then, the blend operation takes the two products and calculates the result that will get stored in the render target.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_ComposeCustomBlendMode</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_ComposeCustomBlendMode"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_ComposeCustomBlendMode")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	public static partial BlendMode ComposeCustomBlendMode(
		BlendFactor sourceColorFactor,
		BlendFactor destinationColorFactor,
		BlendOperation colorOperation,
		BlendFactor sourceAlphaFactor,
		BlendFactor destinationAlphaFactor,
		BlendOperation alphaOperation
	);
	#endregion
}
