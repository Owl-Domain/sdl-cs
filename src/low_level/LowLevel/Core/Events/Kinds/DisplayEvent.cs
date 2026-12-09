namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the information for SDL3 display events.
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct DisplayEvent : ICommonEvent
	{
		#region Fields
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly EventType _type;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly uint _reserved;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly ulong _timestamp;

		/// <summary>The id of the display that the event is for.</summary>
		public readonly DisplayId DisplayId;

		/// <summary>Event dependent data.</summary>
		public readonly int Data1;

		/// <summary>Event dependent data.</summary>
		public readonly int Data2;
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
