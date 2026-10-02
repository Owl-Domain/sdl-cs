namespace OwlDomain.SDL3.LowLevel;

[StructLayout(LayoutKind.Explicit, Size = 128)]
public readonly struct SDLEvent : ISDLCommonEvent
{
	#region Common fields
	[FieldOffset(0)]
	public readonly EventType Type;

	[FieldOffset(4)]
	private readonly uint _reserved;

	[FieldOffset(8)]
	public readonly ulong Timestamp;
	#endregion

	#region Event fields
	[FieldOffset(0)]
	public readonly SDLCommonEvent Common;
	#endregion

	#region Properties
	EventType ISDLCommonEvent.Type => Type;
	ulong ISDLCommonEvent.Timestamp => Timestamp;
	#endregion
}
