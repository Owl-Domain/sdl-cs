namespace OwlDomain.SDL3;

/// <summary>
/// Represents a general SDL3 id.
/// </summary>
public interface ISDLId
{
	#region Properties
	/// <summary>The id.</summary>
	uint Id { get; }

	/// <summary>Whether the id is valid.</summary>
	bool IsValid { get; }
	#endregion
}
