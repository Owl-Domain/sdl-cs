using System.Drawing;

namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents the information for SDL3 window events.
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	public readonly struct WindowEvent : ICommonEvent
	{
		#region Fields
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly EventType _type;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly uint _reserved;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly ulong _timestamp;

		/// <summary>The id of the window that the event is for.</summary>
		public readonly WindowId WindowId;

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

		/// <summary>The window that the event is for.</summary>
		public Window Window => WindowId.Window;

		/// <summary>Whether the window expose event is a live-resize expose event.</summary>
		public bool IsLiveResizeExpose => _type is EventType.WindowExposed && Data1 is 1;

		/// <summary>Interprets <see cref="Data1"/> and <see cref="Data2"/> as an X/Y position.</summary>
		public Point Position => new(Data1, Data2);

		/// <summary>Interprets <see cref="Data1"/> and <see cref="Data2"/> as a width/height for the window.</summary>
		public Size Size => new(Data1, Data2);

		/// <summary>Interprets <see cref="Data1"/> and <see cref="Data2"/> as a width/height for the pixel size.</summary>
		public Size PixelSize => new(Data1, Data2);

		/// <summary>Interprets the <see cref="Data1"/> as a display id.</summary>
		public DisplayId DisplayId => new((uint)Data1);
		#endregion
	}
	#endregion
}
