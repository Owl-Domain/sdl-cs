namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Nested types
	[StructLayout(LayoutKind.Sequential)]
	private readonly struct PaletteData
	{
		#region Fields
		public readonly int Count;
		public readonly Color* Colors;
		public readonly uint Version;
		public readonly int ReferenceCount;
		#endregion
	}

	/// <summary>
	///	Represents a set of indexed colors representing a palette.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_Palette</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Palette"/>.
	/// </remarks>
	[NativeMarshalling(typeof(PaletteMarshaller))]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly struct Palette : IPointer
	{
		#region Fields
		private readonly PaletteData* _data;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public void* Pointer => _data;

		/// <inheritdoc/>
		public nint SafePointer => new(Pointer);

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;

		/// <summary>The amount of colors in the palette.</summary>
		public readonly int Count => _data->Count;

		/// <summary>The colors in the palette.</summary>
		public readonly ReadOnlySpan<Color> Colors => new(_data->Colors, _data->Count);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Palette"/>.</summary>
		/// <param name="pointer">The pointer to the SDL3 palette.</param>
		public Palette(void* pointer) => _data = (PaletteData*)pointer;
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(Palette)} {{ IsValid = ({IsValid}), Count = ({Count}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="palette"/> to a raw pointer.</summary>
		/// <param name="palette">The palette to convert.</param>
		public static implicit operator void*(Palette palette) => palette.Pointer;

		/// <summary>Converts the given <paramref name="palette"/> to a safe pointer.</summary>
		/// <param name="palette">The palette to convert.</param>
		public static implicit operator nint(Palette palette) => palette.SafePointer;

		/// <summary>Converts the given <paramref name="palette"/> to a <see langword="bool"/> value depending on whether the palette is valid.</summary>
		/// <param name="palette">The palette to convert.</param>
		public static implicit operator bool(Palette palette) => palette.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(Palette), MarshalMode.Default, typeof(PaletteMarshaller))]
	internal static unsafe class PaletteMarshaller
	{
		#region Functions
		public static void* ConvertToUnmanaged(Palette managed) => managed.Pointer;
		public static Palette ConvertToManaged(void* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
