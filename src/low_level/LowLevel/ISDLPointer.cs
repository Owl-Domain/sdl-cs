namespace OwlDomain.SDL3.LowLevel;

public unsafe interface ISDLPointer
{
	#region Properties
	void* Pointer { get; }
	public bool IsValid { get; }
	#endregion
}
