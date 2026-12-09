namespace OwlDomain.SDL3.LowLevel;

/// <summary>
/// Represents a general SDL3 pointer.
/// </summary>
public unsafe interface ISDLPointer
{
	#region Properties
	/// <summary>The raw pointer.</summary>
	void* Pointer { get; }

	/// <summary>Whether the pointer is valid.</summary>
	public bool IsValid { get; }
	#endregion
}
