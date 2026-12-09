namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	[NativeMarshalling(typeof(RendererMarshaller))]
	public readonly unsafe struct Renderer : IPointer
	{
		#region Properties
		/// <inheritdoc/>
		public void* Pointer { get; }

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;
		#endregion

		#region Constructors
		public Renderer(void* pointer) => Pointer = pointer;
		#endregion

		#region Operators
		public static implicit operator void*(Renderer renderer) => renderer.Pointer;
		public static implicit operator bool(Renderer renderer) => renderer.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(Renderer), MarshalMode.Default, typeof(RendererMarshaller))]
	internal static unsafe class RendererMarshaller
	{
		#region Functions
		public static void* ConvertToUnmanaged(Renderer managed) => managed.Pointer;
		public static Renderer ConvertToManaged(void* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
