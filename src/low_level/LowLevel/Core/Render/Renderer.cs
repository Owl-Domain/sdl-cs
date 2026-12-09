namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents an SDL renderer handle.
	/// </summary>
	[NativeMarshalling(typeof(RendererMarshaller))]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly unsafe struct Renderer : IPointer
	{
		#region Properties
		/// <inheritdoc/>
		public void* Pointer { get; }

		/// <inheritdoc/>
		public nint SafePointer => new(Pointer);

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Renderer"/>.</summary>
		/// <param name="pointer">The pointer to the SDL3 renderer.</param>
		public Renderer(void* pointer) => Pointer = pointer;
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(Renderer)} {{ IsValid = ({IsValid}), Pointer = ({(nint)Pointer}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="renderer"/> to a raw pointer.</summary>
		/// <param name="renderer">The renderer to convert.</param>
		public static implicit operator void*(Renderer renderer) => renderer.Pointer;

		/// <summary>Converts the given <paramref name="renderer"/> to a safe pointer.</summary>
		/// <param name="renderer">The renderer to convert.</param>
		public static implicit operator nint(Renderer renderer) => renderer.SafePointer;

		/// <summary>Converts the given <paramref name="renderer"/> to a <see langword="bool"/> value depending on whether the renderer is valid.</summary>
		/// <param name="renderer">The renderer to convert.</param>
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
