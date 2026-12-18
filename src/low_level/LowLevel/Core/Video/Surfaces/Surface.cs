namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Nested types
	[StructLayout(LayoutKind.Sequential)]
	private readonly struct SurfaceData
	{
		#region Fields
		public readonly SurfaceFlags Flags;
		public readonly PixelFormat Format;
		public readonly int Width;
		public readonly int Height;
		public readonly int Pitch;
		public readonly void* Pixels;
		public readonly int ReferenceCount;
		private readonly void* _reserved;
		#endregion
	}

	/// <summary>
	/// Represents an SDL surface handle.
	/// </summary>
	/// <remarks>
	/// Pixels are arranged in memory in rows, with the top row first. Each row occupies an amount
	/// of memory given by the pitch (sometimes known as the row stride in non-SDL APIs).<br/>
	/// <br/>
	/// Within each row, pixels are arranged from left to right until the width is reached. Each pixel
	/// occupies a number of bits appropriate for its format, with most formats representing each pixel
	/// as one or more whole bytes (in some indexed formats, instead multiple pixels are packed into each
	/// byte), and a byte order given by the format. After encoding all pixels, any remaining bytes to reach
	/// the pitch are used as padding to reach a desired alignment, and have undefined contents.<br/>
	/// <br/>
	/// When a surface holds YUV format data, the planes are assumed to be contiguous without padding between them, e.g. a 32x32
	/// surface in NV12 format with a pitch of 32 would consist of 32x32 bytes of Y plane followed by 32x16 bytes of UV plane.<br/>
	/// <br/>
	/// When a surface holds MJPG format data, pixels points at the compressed JPEG image and pitch is the length of that data.<br/>
	/// <br/>
	/// This struct is available since SDL 3.2.0 as <c>SDL_Surface</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_Surface"/>.
	/// </remarks>
	[NativeMarshalling(typeof(SurfaceMarshaller))]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly partial struct Surface : IPointer
	{
		#region Constants
		/// <summary>The value representing that VSync is disabled for the surface.</summary>
		public const int VSyncDisabled = 0;

		/// <summary>The value representing that late swap tearing (adaptive vsync) is used for the surface.</summary>
		public const int VSyncAdaptive = -1;
		#endregion

		#region Fields
		private readonly SurfaceData* _data;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public void* Pointer => _data;

		/// <inheritdoc/>
		public nint SafePointer => new(Pointer);

		/// <inheritdoc/>
		public bool IsValid => Pointer is not null;

		/// <summary>The flags of the surface.</summary>
		public SurfaceFlags Flags => _data->Flags;

		/// <summary>The format of the surface.</summary>
		public PixelFormat Format => _data->Format;

		/// <summary>The width of the surface.</summary>
		public int Width => _data->Width;

		/// <summary>The height of the surface.</summary>
		public int Height => _data->Height;

		/// <summary>The distance in bytes between rows of pixels.</summary>
		public int Pitch => _data->Pitch;

		/// <summary>A pointer to the pixels of the surface.</summary>
		/// <remarks>The pixels are writeable if this is not <see langword="null"/>.</remarks>
		public void* Pixels => _data->Pixels;

		/// <summary>Application reference count, used when freeing the surface.</summary>
		public int ReferenceCount => _data->ReferenceCount;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="Surface"/>.</summary>
		/// <param name="pointer">The pointer to the SDL3 surface.</param>
		public Surface(void* pointer) => _data = (SurfaceData*)pointer;
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(Surface)} {{ IsValid = ({IsValid}), Size = ({Width}x{Height}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="surface"/> to a raw pointer.</summary>
		/// <param name="surface">The surface to convert.</param>
		public static implicit operator void*(Surface surface) => surface.Pointer;

		/// <summary>Converts the given <paramref name="surface"/> to a safe pointer.</summary>
		/// <param name="surface">The surface to convert.</param>
		public static implicit operator nint(Surface surface) => surface.SafePointer;

		/// <summary>Converts the given <paramref name="surface"/> to a <see langword="bool"/> value depending on whether the surface is valid.</summary>
		/// <param name="surface">The surface to convert.</param>
		public static implicit operator bool(Surface surface) => surface.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(Surface), MarshalMode.Default, typeof(SurfaceMarshaller))]
	internal static unsafe class SurfaceMarshaller
	{
		#region Functions
		public static void* ConvertToUnmanaged(Surface managed) => managed.Pointer;
		public static Surface ConvertToManaged(void* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
