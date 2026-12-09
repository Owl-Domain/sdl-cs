namespace OwlDomain.SDL3.LowLevel;

/// <summary>
/// Represents an id for an SDL window.
/// </summary>
/// <param name="Id">The id of the window.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct WindowId(uint Id) : ISDLId
{
	#region Properties
	/// <inheritdoc/>
	public bool IsValid => Id is not 0;
	#endregion
}
