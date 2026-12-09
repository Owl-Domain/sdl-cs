namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the union of all of the events available in SDL3.
	/// </summary>
	[StructLayout(LayoutKind.Explicit, Size = 128)]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly struct Event : ICommonEvent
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
		public readonly CommonEvent Common;

		/// <summary>The information for display events.</summary>
		/// <remarks>This is only available if the event is a display event.</remarks>
		[FieldOffset(0)]
		public readonly DisplayEvent Display;

		/// <summary>The information for window events.</summary>
		/// <remarks>This is only available if the event is a window event.</remarks>
		[FieldOffset(0)]
		public readonly WindowEvent Window;
		#endregion

		#region Methods
		/// <summary>Checks whether the event is a display event.</summary>
		/// <param name="display">The information relating to the display event.</param>
		/// <returns><see langword="true"/> if the event is a display event, <see langword="false"/> otherwise.</returns>
		public bool IsDisplay(out DisplayEvent display)
		{
			if (Type.IsForDisplay)
			{
				display = Display;
				return true;
			}

			display = default;
			return false;
		}

		/// <summary>Checks whether the event is a window event.</summary>
		/// <param name="window">The information relating to the window event.</param>
		/// <returns><see langword="true"/> if the event is a window event, <see langword="false"/> otherwise.</returns>
		public bool IsWindow(out WindowEvent window)
		{
			if (Type.IsForWindow)
			{
				window = Window;
				return true;
			}

			window = default;
			return false;
		}
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(Event)} {{ Type = ({Type}) }}";
		#endregion
	}
	#endregion
}
