namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Nested types
	[StructLayout(LayoutKind.Sequential)]
	private readonly struct PixelFormatDetailsData
	{
		#region Fields
		public readonly PixelFormat Format;
		public readonly byte BitsPerPixel;
		public readonly byte BytesPerPixel;
		private readonly byte _padding1;
		private readonly byte _padding2;
		public readonly uint RedMask;
		public readonly uint GreenMask;
		public readonly uint BlueMask;
		public readonly uint AlphaMask;
		public readonly byte RedBits;
		public readonly byte GreenBits;
		public readonly byte BlueBits;
		public readonly byte AlphaBits;
		public readonly byte RedShift;
		public readonly byte GreenShift;
		public readonly byte BlueShift;
		public readonly byte AlphaShift;
		#endregion
	}

	/// <summary>
	/// Represents an SDL pixel format details handle.
	/// </summary>
	[NativeMarshalling(typeof(PixelFormatDetailsMarshaller))]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly partial struct PixelFormatDetails : IPointer
	{
		#region Fields
		private readonly PixelFormatDetailsData* _data;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public void* Pointer => _data;

		/// <inheritdoc/>
		public nint SafePointer => new(Pointer);

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;

		/// <summary>The pixel format itself.</summary>
		public readonly PixelFormat Format => _data->Format;

		/// <summary>The amount of bits per pixel.</summary>
		public readonly int BitsPerPixel => _data->BitsPerPixel;

		/// <summary>The amount of bytes per pixel.</summary>
		public readonly int BytesPerPixel => _data->BytesPerPixel;

		/// <summary>The mask for the red channel.</summary>
		public readonly uint RedMask => _data->RedMask;

		/// <summary>The mask for the green channel.</summary>
		public readonly uint GreenMask => _data->GreenMask;

		/// <summary>The mask for the blue channel.</summary>
		public readonly uint BlueMask => _data->BlueMask;

		/// <summary>The mask for the alpha channel.</summary>
		public readonly uint AlphaMask => _data->AlphaMask;

		/// <summary>The amount of bits used for the red channel.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte RedBits => _data->RedBits;

		/// <summary>The amount of bits used for the green channel.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte GreenBits => _data->GreenBits;

		/// <summary>The amount of bits used for the blue channel.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte BlueBits => _data->BlueBits;

		/// <summary>The amount of bits used for the alpha channel.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte AlphaBits => _data->AlphaBits;

		/// <summary>The bit shift to apply to the value to be able to get value for the red channel using the <see cref="RedMask"/> value.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte RedShift => _data->RedShift;

		/// <summary>The bit shift to apply to the value to be able to get value for the green channel using the <see cref="GreenMask"/> value.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte GreenShift => _data->GreenShift;

		/// <summary>The bit shift to apply to the value to be able to get value for the blue channel using the <see cref="BlueMask"/> value.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte BlueShift => _data->BlueShift;

		/// <summary>The bit shift to apply to the value to be able to get value for the alpha channel using the <see cref="AlphaMask"/> value.</summary>
		/// <remarks>The documentation for this is my interpretation, the SDL wiki is missing any official documentation.</remarks>
		public readonly byte AlphaShift => _data->AlphaShift;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="PixelFormatDetails"/>.</summary>
		/// <param name="pointer">The pointer to the SDL3 pixel format details.</param>
		public PixelFormatDetails(void* pointer) => _data = (PixelFormatDetailsData*)pointer;
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(PixelFormatDetails)} {{ IsValid = ({IsValid}), Pointer = ({(nint)Pointer}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given pixel format <paramref name="details"/> to a raw pointer.</summary>
		/// <param name="details">The pixel format details to convert.</param>
		public static implicit operator void*(PixelFormatDetails details) => details.Pointer;

		/// <summary>Converts the given pixel format <paramref name="details"/> to a safe pointer.</summary>
		/// <param name="details">The pixel format details to convert.</param>
		public static implicit operator nint(PixelFormatDetails details) => details.SafePointer;

		/// <summary>Converts the given pixel format <paramref name="details"/> to a <see langword="bool"/> value depending on whether the details is valid.</summary>
		/// <param name="details">The pixel format details to convert.</param>
		public static implicit operator bool(PixelFormatDetails details) => details.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(PixelFormatDetails), MarshalMode.Default, typeof(PixelFormatDetailsMarshaller))]
	internal static unsafe class PixelFormatDetailsMarshaller
	{
		#region Functions
		public static void* ConvertToUnmanaged(PixelFormatDetails managed) => managed.Pointer;
		public static PixelFormatDetails ConvertToManaged(void* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
