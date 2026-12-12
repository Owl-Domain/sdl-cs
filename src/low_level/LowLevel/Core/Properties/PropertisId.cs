namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents an id for an SDL properties object.
	/// </summary>
	[NativeMarshalling(typeof(PropertiesIdMarshaller))]
	[StructLayout(LayoutKind.Sequential)]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly struct PropertiesId : IId
	{
		#region Properties
		/// <inheritdoc/>
		public uint Id { get; }

		/// <inheritdoc/>
		public bool IsValid => Id is not 0;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="PropertiesId"/>.</summary>
		/// <param name="id">The id of the properties object.</param>
		public PropertiesId(uint id) => Id = id;
		#endregion

		#region Methods
		/// <inheritdoc/>
		public override string ToString() => Id.ToString();
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(PropertiesId)} {{ Id = ({Id}), IsValid = ({IsValid}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="propertiesId"/> to a raw id.</summary>
		/// <param name="propertiesId">The properties id to convert.</param>
		public static implicit operator uint(PropertiesId propertiesId) => propertiesId.Id;

		/// <summary>Converts the given <paramref name="propertiesId"/> to a <see langword="bool"/> value depending on whether the properties id is valid.</summary>
		/// <param name="propertiesId">The properties id to convert.</param>
		public static implicit operator bool(PropertiesId propertiesId) => propertiesId.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(PropertiesId), MarshalMode.Default, typeof(PropertiesIdMarshaller))]
	internal static class PropertiesIdMarshaller
	{
		#region Functions
		public static uint ConvertToUnmanaged(PropertiesId propertiesId) => propertiesId.Id;
		public static PropertiesId ConvertToManaged(uint id) => new(id);
		#endregion
	}
	#endregion
}
