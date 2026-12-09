namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents a general SDL3 pointer.
	/// </summary>
	public unsafe interface IPointer
	{
		#region Properties
		/// <summary>The raw pointer.</summary>
		void* Pointer { get; }

		/// <summary>The safe pointer.</summary>
		nint SafePointer { get; }

		/// <summary>Whether the pointer is valid.</summary>
		public bool IsValid { get; }
		#endregion
	}
	#endregion
}
