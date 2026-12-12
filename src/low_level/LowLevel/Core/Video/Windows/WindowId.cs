namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents an id for an SDL window.
	/// </summary>
	[NativeMarshalling(typeof(WindowIdMarshaller))]
	[StructLayout(LayoutKind.Sequential)]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly struct WindowId : IId
	{
		#region Properties
		/// <inheritdoc/>
		public uint Id { get; }

		/// <inheritdoc/>
		public bool IsValid => Id is not 0;

		/// <summary>Gets the window associated with the current id.</summary>
		public Window Window => GetWindowFromId(this);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="WindowId"/>.</summary>
		/// <param name="id">The id of the window.</param>
		public WindowId(uint id) => Id = id;
		#endregion

		#region Methods
		/// <inheritdoc/>
		public override string ToString() => Id.ToString();
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(WindowId)} {{ Id = ({Id}), IsValid = ({IsValid}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="windowId"/> to a raw id.</summary>
		/// <param name="windowId">The window id to convert.</param>
		public static implicit operator uint(WindowId windowId) => windowId.Id;

		/// <summary>Converts the given <paramref name="windowId"/> to a <see langword="bool"/> value depending on whether the window id is valid.</summary>
		/// <param name="windowId">The window id to convert.</param>
		public static implicit operator bool(WindowId windowId) => windowId.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(WindowId), MarshalMode.Default, typeof(WindowIdMarshaller))]
	internal static class WindowIdMarshaller
	{
		#region Functions
		public static uint ConvertToUnmanaged(WindowId windowId) => windowId.Id;
		public static WindowId ConvertToManaged(uint id) => new(id);
		#endregion
	}
	#endregion
}
