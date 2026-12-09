namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the common properties in all SDL3 events.
	/// </summary>
	public interface ICommonEvent
	{
		#region Properties
		/// <summary>The type of the event.</summary>
		EventType Type { get; }

		/// <summary>The time stamp when the event was received.</summary>
		TimeSpan Timestamp { get; }
		#endregion
	}

	/// <summary>
	/// Represents the information for all SDL3 events.
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct CommonEvent : ICommonEvent
	{
		#region Fields
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly EventType _type;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly uint _reserved;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly ulong _timestamp;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public EventType Type => _type;

		/// <inheritdoc/>
		public TimeSpan Timestamp => TimeSpan.FromNanoseconds(_timestamp);
		#endregion
	}
	#endregion
}
