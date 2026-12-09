namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a general SDL3 id.
	/// </summary>
	public interface IId
	{
		#region Properties
		/// <summary>The id.</summary>
		uint Id { get; }

		/// <summary>Whether the id is valid.</summary>
		bool IsValid { get; }
		#endregion
	}
	#endregion
}
