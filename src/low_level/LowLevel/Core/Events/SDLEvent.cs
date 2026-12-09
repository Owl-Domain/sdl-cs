namespace OwlDomain.SDL3.LowLevel;

/// <summary>
/// Represents the union of all of the events available in SDL3.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 128)]
[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
public readonly struct SDLEvent : ISDLCommonEvent
{
	#region Common fields
	[FieldOffset(0), DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly EventType _type;

	[FieldOffset(4), DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly uint _reserved;

	[FieldOffset(8), DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ulong _timestamp;
	#endregion

	#region Properties
	/// <inheritdoc/>
	public EventType Type => _type;

	/// <inheritdoc/>
	public TimeSpan Timestamp => TimeSpan.FromNanoseconds(_timestamp);
	#endregion

	#region Event fields
	/// <summary>The event containing the information common to all events.</summary>
	/// <remarks>This is always available as long as the event <see cref="Type"/> is valid.</remarks>
	[FieldOffset(0)]
	public readonly SDLCommonEvent Common;

	/// <summary>The event containing the information for display events.</summary>
	/// <remarks>This is only available if the event is a display event.</remarks>
	[FieldOffset(0)]
	public readonly SDLDisplayEvent Display;
	#endregion

	#region Helpers
	[ExcludeFromCodeCoverage]
	private string DebuggerDisplay() => $"{nameof(SDLEvent)} {{ Type = ({Type}) }}";
	#endregion
}
