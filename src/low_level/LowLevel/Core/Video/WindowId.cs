namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents an id for an SDL window.
	/// </summary>
	/// <param name="Id">The id of the window.</param>
	[StructLayout(LayoutKind.Sequential)]
	public readonly record struct WindowId(uint Id) : IId
	{
		#region Properties
		/// <inheritdoc/>
		public bool IsValid => Id is not 0;
		#endregion
	}
	#endregion
}
