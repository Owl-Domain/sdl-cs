namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Represents an SDL window handle.
	/// </summary>
	[NativeMarshalling(typeof(WindowMarshaller))]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly unsafe partial struct Window : IPointer
	{
		#region Properties
		/// <inheritdoc/>
		public void* Pointer { get; }

		/// <inheritdoc/>
		public nint SafePointer => new(Pointer);

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;

		/// <summary>The id of the window.</summary>
		public WindowId Id => GetWindowId(this);

		/// <summary>The content scale relative to the pixel size of the current window.</summary>
		public float DisplayScale => GetWindowDisplayScale(this);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Window"/>.</summary>
		/// <param name="pointer">The pointer to the SDL3 window.</param>
		public Window(void* pointer) => Pointer = pointer;
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(Window)} {{ IsValid = ({IsValid}), Id = ({Id}), Pointer = ({(nint)Pointer}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="window"/> to a raw pointer.</summary>
		/// <param name="window">The window to convert.</param>
		public static implicit operator void*(Window window) => window.Pointer;

		/// <summary>Converts the given <paramref name="window"/> to a safe pointer.</summary>
		/// <param name="window">The window to convert.</param>
		public static implicit operator nint(Window window) => window.SafePointer;

		/// <summary>Converts the given <paramref name="window"/> to a <see langword="bool"/> value depending on whether the window is valid.</summary>
		/// <param name="window">The window to convert.</param>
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
