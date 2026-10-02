namespace OwlDomain.SDL3.LowLevel;

[NativeMarshalling(typeof(SDLWindowMarshaller))]
public readonly unsafe struct SDLWindow : ISDLPointer
{
	#region Properties
	public void* Pointer { get; }
	public bool IsValid => Pointer is not null;
	#endregion

	#region Constructors
	public SDLWindow(void* pointer) => Pointer = pointer;
	#endregion

	#region Operators
	public static implicit operator void*(SDLWindow window) => window.Pointer;
	public static implicit operator bool(SDLWindow window) => window.IsValid;
	#endregion
}

[CustomMarshaller(typeof(SDLWindow), MarshalMode.Default, typeof(SDLWindowMarshaller))]
internal static unsafe class SDLWindowMarshaller
{
	#region Functions
	public static void* ConvertToUnmanaged(SDLWindow managed) => managed.Pointer;
	public static SDLWindow ConvertToManaged(void* pointer) => new(pointer);
	#endregion
}
