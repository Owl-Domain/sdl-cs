namespace OwlDomain.SDL3.LowLevel;

/// <summary>
/// Represents an id for an SDL display.
/// </summary>
/// <param name="Id">The id of the display.</param>
/// <remarks>If the display is disconnected and reconnected then it will get a new id.</remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct DisplayId(uint Id) : ISDLId
{
	#region Properties
	/// <inheritdoc/>
	public bool IsValid => Id is not 0;
	#endregion
}
