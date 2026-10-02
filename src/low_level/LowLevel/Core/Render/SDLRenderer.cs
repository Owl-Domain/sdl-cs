namespace OwlDomain.SDL3.LowLevel;

[NativeMarshalling(typeof(SDLRendererMarshaller))]
public readonly unsafe struct SDLRenderer : ISDLPointer
{
	#region Properties
	public void* Pointer { get; }
	public bool IsValid => Pointer is not null;
	#endregion

	#region Constructors
	public SDLRenderer(void* pointer) => Pointer = pointer;
	#endregion

	#region Operators
	public static implicit operator void*(SDLRenderer renderer) => renderer.Pointer;
	public static implicit operator bool(SDLRenderer renderer) => renderer.IsValid;
	#endregion
}

[CustomMarshaller(typeof(SDLRenderer), MarshalMode.Default, typeof(SDLRendererMarshaller))]
internal static unsafe class SDLRendererMarshaller
{
	#region Functions
	public static void* ConvertToUnmanaged(SDLRenderer managed) => managed.Pointer;
	public static SDLRenderer ConvertToManaged(void* pointer) => new(pointer);
	#endregion
}
