namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	[NativeMarshalling(typeof(WindowMarshaller))]
	public readonly unsafe struct Window : IPointer
	{
		#region Properties
		/// <inheritdoc/>
		public void* Pointer { get; }

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;
		#endregion

		#region Constructors
		public Window(void* pointer) => Pointer = pointer;
		#endregion

		#region Operators
		public static implicit operator void*(Window window) => window.Pointer;
		public static implicit operator bool(Window window) => window.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(Window), MarshalMode.Default, typeof(WindowMarshaller))]
	internal static unsafe class WindowMarshaller
	{
		#region Functions
		public static void* ConvertToUnmanaged(Window managed) => managed.Pointer;
		public static Window ConvertToManaged(void* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
