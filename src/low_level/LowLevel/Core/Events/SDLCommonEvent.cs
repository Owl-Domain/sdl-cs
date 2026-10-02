namespace OwlDomain.SDL3.LowLevel;

public interface ISDLCommonEvent
{
	#region Properties
	EventType Type { get; }
	ulong Timestamp { get; }
	#endregion
}

[StructLayout(LayoutKind.Sequential)]
public readonly struct SDLCommonEvent : ISDLCommonEvent
{
	#region Fields
	public readonly EventType Type;
	private readonly uint _reserved;
	public readonly ulong Timestamp;
	#endregion

	#region Properties
	EventType ISDLCommonEvent.Type => Type;
	ulong ISDLCommonEvent.Timestamp => Timestamp;
	#endregion
}
