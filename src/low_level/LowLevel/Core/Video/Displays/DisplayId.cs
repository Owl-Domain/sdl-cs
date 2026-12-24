namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents an id for an SDL display.
	/// </summary>
	/// <remarks>If the display is disconnected and reconnected then it will get a new id.</remarks>
	[NativeMarshalling(typeof(DisplayIdMarshaller))]
	[StructLayout(LayoutKind.Sequential)]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly record struct DisplayId : IId
	{
		#region Properties
		/// <inheritdoc/>
		public uint Id { get; }

		/// <inheritdoc/>
		public bool IsValid => Id is not 0;

		/// <summary>The current display mode.</summary>
		public DisplayMode CurrentDisplayMode => GetCurrentDisplayMode(this);

		/// <summary>The desktop display mode.</summary>
		public DisplayMode DesktopDisplayMode => GetDesktopDisplayMode(this);

		/// <summary>The name of the display.</summary>
		public String Name => GetDisplayName(this);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="DisplayId"/>.</summary>
		/// <param name="id">The id of the window.</param>
		public DisplayId(uint id) => Id = id;
		#endregion

		#region Methods
		/// <inheritdoc/>
		public override string ToString() => Id.ToString();
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(DisplayId)} {{ Id = ({Id}), IsValid = ({IsValid}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="displayId"/> to a raw id.</summary>
		/// <param name="displayId">The display id to convert.</param>
		public static implicit operator uint(DisplayId displayId) => displayId.Id;

		/// <summary>Converts the given <paramref name="displayId"/> to a <see langword="bool"/> value depending on whether the display id is valid.</summary>
		/// <param name="displayId">The display id to convert.</param>
		public static implicit operator bool(DisplayId displayId) => displayId.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(DisplayId), MarshalMode.Default, typeof(DisplayIdMarshaller))]
	internal static class DisplayIdMarshaller
	{
		#region Functions
		public static uint ConvertToUnmanaged(DisplayId windowId) => windowId.Id;
		public static DisplayId ConvertToManaged(uint id) => new(id);
		#endregion
	}
	#endregion
}
